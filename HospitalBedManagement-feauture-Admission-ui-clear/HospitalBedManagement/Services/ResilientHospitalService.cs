using Polly;
using Polly.Retry;
using Polly.Timeout;
using HospitalBedManagement.Data;
using HospitalBedManagement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace HospitalBedManagement.Services
{
    public class ResilientHospitalService
    {
        private readonly HospitalDbContext _context;
        private readonly AsyncPolicy _resiliencePolicy;

        public ResilientHospitalService(HospitalDbContext context)
        {
            _context = context;
            
            var retryPolicy = Policy.Handle<DbUpdateException>()
                .WaitAndRetryAsync(3, i => TimeSpan.FromSeconds(Math.Pow(2, i)));
                
            var timeoutPolicy = Policy.TimeoutAsync(5); // 5 seconds timeout

            _resiliencePolicy = Policy.WrapAsync(retryPolicy, timeoutPolicy);
        }

        public async Task<Admission> AdmitPatientAsync(Admission admission)
        {
            return await _resiliencePolicy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _context.Admissions.Add(admission);
                    
                    var bed = await _context.Beds.FindAsync(admission.BedId);
                    if (bed != null)
                    {
                        if (bed.Status == BedStatus.Occupied)
                        {
                            // Explicitly fail and allow outer code to show the single user-facing message
                            throw new BedOccupiedException("Current patient is not discharged yet");
                        }

                        bed.Status = BedStatus.Occupied;
                        bed.LastStatusUpdate = DateTime.UtcNow;
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return admission;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }

        public async Task<bool> DischargePatientAsync(int admissionId)
        {
             return await _resiliencePolicy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var admission = await _context.Admissions.Include(a => a.Bed).FirstOrDefaultAsync(a => a.Id == admissionId);
                    if (admission == null || admission.IsDischarged) return false;

                    int bedId = admission.BedId;
                    admission.IsDischarged = true;
                    admission.ActualDischargeDate = DateTime.UtcNow;
                    
                    if (admission.Bed != null)
                    {
                        admission.Bed.Status = BedStatus.Cleaning; // Set to cleaning initially
                        admission.Bed.LastStatusUpdate = DateTime.UtcNow;
                    }

                    await _context.SaveChangesAsync();

                    // CHECK WAITLIST: Is someone waiting for THIS specific bed?
                    var nextMatch = await _context.WaitingList
                        .Where(w => w.PreferredBedId == bedId)
                        .OrderBy(w => w.AddedDate)
                        .FirstOrDefaultAsync();

                    if (nextMatch != null)
                    {
                        // Only auto-admit if bed is actually available (guard against race)
                        var bed = await _context.Beds.FindAsync(bedId);
                        if (bed != null && bed.Status != BedStatus.Occupied)
                        {
                            var newAdmission = new Admission
                            {
                                Patient = new Patient {
                                    Name = nextMatch.PatientName,
                                    Age = nextMatch.Age,
                                    Gender = nextMatch.Gender,
                                    ContactNumber = nextMatch.ContactNumber,
                                    MedicalCondition = nextMatch.MedicalCondition
                                },
                                BedId = bedId,
                                AdmissionDate = DateTime.UtcNow,
                                PredictedDischargeDate = DateTime.UtcNow.AddDays(3) // Default
                            };

                            _context.Admissions.Add(newAdmission);

                            bed.Status = BedStatus.Occupied;
                            bed.LastStatusUpdate = DateTime.UtcNow;

                            _context.WaitingList.Remove(nextMatch);
                            await _context.SaveChangesAsync();
                        }
                        // else: leave nextMatch on the waiting list
                    }

                    await EnsureMinimumAvailabilityAsync();
                    await transaction.CommitAsync();
                    return true;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }

        public async Task<bool> UpdateAdmissionAsync(int id, DateTime newPredictedDate, int? newBedId)
        {
            return await _resiliencePolicy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var admission = await _context.Admissions.Include(a => a.Bed).FirstOrDefaultAsync(a => a.Id == id);
                    if (admission == null || admission.IsDischarged) return false;

                    admission.PredictedDischargeDate = newPredictedDate;

                    if (newBedId.HasValue && newBedId.Value != admission.BedId)
                    {
                        // Transfer Bed
                        var oldBed = admission.Bed;
                        var newBed = await _context.Beds.FindAsync(newBedId.Value);

                        if (newBed == null)
                        {
                            throw new Exception("New bed not found.");
                        }

                        if (newBed.Status != BedStatus.Available)
                        {
                            if (newBed.Status == BedStatus.Occupied)
                                throw new BedOccupiedException("Current patient is not discharged yet");

                            throw new Exception("New bed is not available.");
                        }

                        if (oldBed != null)
                        {
                            oldBed.Status = BedStatus.Cleaning;
                            oldBed.LastStatusUpdate = DateTime.UtcNow;
                        }

                        newBed.Status = BedStatus.Occupied;
                        newBed.LastStatusUpdate = DateTime.UtcNow;
                        admission.BedId = newBedId.Value;
                    }

                    await _context.SaveChangesAsync();
                    await EnsureMinimumAvailabilityAsync(); // CHECK HERE
                    await transaction.CommitAsync();
                    return true;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }

        public async Task<bool> CompleteCleaningAsync(int bedId)
        {
            return await _resiliencePolicy.ExecuteAsync(async () =>
            {
                var bed = await _context.Beds.FindAsync(bedId);
                if (bed == null || (bed.Status != BedStatus.Cleaning && bed.Status != BedStatus.Maintenance))
                {
                    return false;
                }

                bed.Status = BedStatus.Available;
                bed.LastStatusUpdate = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            });
        }

        public async Task SyncBedOccupancyAsync()
        {
            await _resiliencePolicy.ExecuteAsync(async () =>
            {
                var occupiedBeds = await _context.Beds
                    .Where(b => b.Status == BedStatus.Occupied)
                    .ToListAsync();
                
                var activeBedIds = await _context.Admissions
                    .Where(a => !a.IsDischarged)
                    .Select(a => a.BedId)
                    .Distinct()
                    .ToListAsync();

                bool changes = false;
                foreach (var bed in occupiedBeds)
                {
                    if (!activeBedIds.Contains(bed.Id))
                    {
                        // Ghost occupancy detected - fix it
                        bed.Status = BedStatus.Available;
                        bed.LastStatusUpdate = DateTime.UtcNow;
                        changes = true;

                        // AUTO-PROMOTE CHECK: Is anyone waiting for THIS bed?
                        var nextMatch = await _context.WaitingList
                            .Where(w => w.PreferredBedId == bed.Id)
                            .OrderBy(w => w.AddedDate)
                            .FirstOrDefaultAsync();

                        if (nextMatch != null)
                        {
                            var newAdmission = new Admission
                            {
                                Patient = new Patient {
                                    Name = nextMatch.PatientName,
                                    Age = nextMatch.Age,
                                    Gender = nextMatch.Gender,
                                    ContactNumber = nextMatch.ContactNumber,
                                    MedicalCondition = nextMatch.MedicalCondition
                                },
                                BedId = bed.Id,
                                AdmissionDate = DateTime.UtcNow,
                                PredictedDischargeDate = DateTime.UtcNow.AddDays(3)
                            };

                            _context.Admissions.Add(newAdmission);
                            bed.Status = BedStatus.Occupied;
                            _context.WaitingList.Remove(nextMatch);
                        }
                    }
                }

                if (changes)
                {
                    await _context.SaveChangesAsync();
                }
            });
        }

        public async Task<bool> PromoteFromWaitlistAsync(int waitingListId, int bedId)
        {
            return await _resiliencePolicy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var entry = await _context.WaitingList.FindAsync(waitingListId);
                    var bed = await _context.Beds.FindAsync(bedId);

                    if (entry == null || bed == null) return false;

                    if (bed.Status == BedStatus.Occupied)
                        throw new BedOccupiedException("Selected bed is occupied.");

                    var admission = new Admission
                    {
                        Patient = new Patient
                        {
                            Name = entry.PatientName,
                            Age = entry.Age,
                            Gender = entry.Gender,
                            ContactNumber = entry.ContactNumber,
                            MedicalCondition = entry.MedicalCondition
                        },
                        BedId = bedId,
                        AdmissionDate = DateTime.UtcNow,
                        PredictedDischargeDate = DateTime.UtcNow.AddDays(3) // Default
                    };

                    _context.Admissions.Add(admission);
                    _context.WaitingList.Remove(entry);

                    bed.Status = BedStatus.Occupied;
                    bed.LastStatusUpdate = DateTime.UtcNow;

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return true;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }

        private async Task EnsureMinimumAvailabilityAsync()
        {
            var availableCount = await _context.Beds.CountAsync(b => b.Status == BedStatus.Available);
            if (availableCount < 2)
            {
                int needed = 2 - availableCount;
                var bedsToRestore = await _context.Beds
                    .Where(b => b.Status == BedStatus.Cleaning || b.Status == BedStatus.Maintenance)
                    .OrderBy(b => b.LastStatusUpdate)
                    .Take(needed)
                    .ToListAsync();

                foreach (var bed in bedsToRestore)
                {
                    bed.Status = BedStatus.Available;
                    bed.LastStatusUpdate = DateTime.UtcNow;
                }

                if (bedsToRestore.Any())
                {
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}
