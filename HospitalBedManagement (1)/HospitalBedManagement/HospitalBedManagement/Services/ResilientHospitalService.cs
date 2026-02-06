using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Data;
using HospitalBedManagement.Models;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace HospitalBedManagement.Services
{
    public class ResilientHospitalService
    {
        private readonly HospitalDbContext _context;

        public ResilientHospitalService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<Admission> AdmitPatientAsync(Admission admission)
        {
            using var tx = await _context.Database.BeginTransactionAsync();

            try
            {
                // Attach existing patient if exists
                if (admission.Patient != null)
                {
                    // Name Splitting for Search
                    var names = (admission.Patient.Name ?? "").Split(' ', 2);
                    var fname = names.Length > 0 ? names[0] : "";
                    
                    var existing = await _context.Patients
                        .FirstOrDefaultAsync(p =>
                            p.FirstName == fname && 
                            (names.Length < 2 || p.LastName == names[1]));

                    if (existing != null)
                    {
                        admission.Patient = existing;
                        admission.PatientId = existing.Id;
                    }
                }

                var bed = await _context.Beds.FindAsync(admission.BedId);
                if (bed == null || bed.Status != BedStatus.Available)
                    throw new Exception("Bed not available");

                bed.Status = BedStatus.Occupied;
                bed.LastStatusUpdate = DateTime.UtcNow;

                _context.Admissions.Add(admission);
                await _context.SaveChangesAsync();

                await tx.CommitAsync();
                return admission;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DischargePatientAsync(int admissionId)
        {
            using var tx = await _context.Database.BeginTransactionAsync();

            try
            {
                var admission = await _context.Admissions
                    .Include(a => a.Patient)
                    .Include(a => a.Bed)
                    .FirstOrDefaultAsync(a => a.Id == admissionId);

                if (admission == null || admission.IsDischarged)
                    return false;

                admission.IsDischarged = true;
                admission.ActualDischargeDate = DateTime.UtcNow;

                if (admission.Bed != null)
                {
                    admission.Bed.Status = BedStatus.Cleaning;
                    admission.Bed.LastStatusUpdate = DateTime.UtcNow;
                }

                // Debug Logging
                Console.WriteLine($"[DEBUG] Discharging Admission {admission.Id}. Patient ID: {admission.PatientId}");
                if(admission.Patient != null)
                {
                     Console.WriteLine($"[DEBUG] Loaded Patient: {admission.Patient.FirstName} {admission.Patient.LastName} (Computed: {admission.Patient.Name})");
                }
                else
                {
                     Console.WriteLine($"[DEBUG] Patient Object is NULL!");
                }

                // Safely get Patient Name
                string pName = "Unknown";
                int pAge = 0;
                string pGender = "N/A";
                string pCondition = "N/A";

                if (admission.Patient != null)
                {
                    pName = admission.Patient.Name;
                    pAge = admission.Patient.Age;
                    pGender = admission.Patient.Gender;
                    pCondition = admission.Patient.MedicalCondition;
                }
                else if (admission.PatientId > 0)
                {
                    // Fallback fetch
                    var p = await _context.Patients.FindAsync(admission.PatientId);
                    if (p != null)
                    {
                        pName = p.Name;
                        pAge = p.Age;
                        pGender = p.Gender;
                        pCondition = p.MedicalCondition;
                    }
                }

                // Archive
                _context.DischargedPatients.Add(new DischargedPatient
                {
                    AdmissionId = admission.Id,
                    PatientId = admission.PatientId > 0 ? admission.PatientId : null,
                    PatientName = pName,
                    Age = pAge,
                    Gender = pGender,
                    AdmissionDate = admission.AdmissionDate,
                    DischargeDate = admission.ActualDischargeDate.Value,
                    MedicalCondition = pCondition,
                    BedNumber = admission.Bed?.BedNumber ?? "N/A"
                });

                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Discharge Error: {ex}");
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateAdmissionAsync(int id, DateTime newPredictedDate, int? newBedId)
        {
            using var tx = await _context.Database.BeginTransactionAsync();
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

                    if (newBed == null || newBed.Status != BedStatus.Available)
                    {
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
                await tx.CommitAsync();
                return true;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> CompleteCleaningAsync(int bedId)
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
        }
    }
}
