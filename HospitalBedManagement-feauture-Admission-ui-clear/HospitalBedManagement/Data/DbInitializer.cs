using HospitalBedManagement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace HospitalBedManagement.Data
{
    public static class DbInitializer
    {
        public static void Initialize(HospitalDbContext context)
        {
            // Apply pending migrations (preferred when using EF Migrations)
            context.Database.Migrate();

            // 1. Ensure Beds exist
            var beds = new Bed[]
            {
                new Bed { BedNumber = "GEN-101", RoomNumber = "101", Ward = WardType.General, Status = BedStatus.Available },
                new Bed { BedNumber = "GEN-102", RoomNumber = "101", Ward = WardType.General, Status = BedStatus.Available },
                new Bed { BedNumber = "GEN-103", RoomNumber = "102", Ward = WardType.General, Status = BedStatus.Occupied },
                new Bed { BedNumber = "GEN-104", RoomNumber = "102", Ward = WardType.General, Status = BedStatus.Available },
                new Bed { BedNumber = "GEN-105", RoomNumber = "103", Ward = WardType.General, Status = BedStatus.Available },
                new Bed { BedNumber = "GEN-106", RoomNumber = "103", Ward = WardType.General, Status = BedStatus.Cleaning },
                new Bed { BedNumber = "GEN-107", RoomNumber = "104", Ward = WardType.General, Status = BedStatus.Available },
                new Bed { BedNumber = "GEN-108", RoomNumber = "104", Ward = WardType.General, Status = BedStatus.Available },
                new Bed { BedNumber = "GEN-109", RoomNumber = "105", Ward = WardType.General, Status = BedStatus.Available },
                new Bed { BedNumber = "GEN-110", RoomNumber = "105", Ward = WardType.General, Status = BedStatus.Maintenance },

                new Bed { BedNumber = "SUR-201", RoomNumber = "201", Ward = WardType.Surgical, Status = BedStatus.Available },
                new Bed { BedNumber = "SUR-202", RoomNumber = "201", Ward = WardType.Surgical, Status = BedStatus.Maintenance },
                new Bed { BedNumber = "SUR-203", RoomNumber = "202", Ward = WardType.Surgical, Status = BedStatus.Available },
                new Bed { BedNumber = "SUR-204", RoomNumber = "202", Ward = WardType.Surgical, Status = BedStatus.Occupied },
                new Bed { BedNumber = "SUR-205", RoomNumber = "203", Ward = WardType.Surgical, Status = BedStatus.Available },
                new Bed { BedNumber = "SUR-206", RoomNumber = "203", Ward = WardType.Surgical, Status = BedStatus.Occupied },
                new Bed { BedNumber = "SUR-207", RoomNumber = "204", Ward = WardType.Surgical, Status = BedStatus.Available },
                new Bed { BedNumber = "SUR-208", RoomNumber = "204", Ward = WardType.Surgical, Status = BedStatus.Cleaning },

                new Bed { BedNumber = "ICU-301", RoomNumber = "301", Ward = WardType.ICU, Status = BedStatus.Available },
                new Bed { BedNumber = "ICU-302", RoomNumber = "301", Ward = WardType.ICU, Status = BedStatus.Occupied },
                new Bed { BedNumber = "ICU-303", RoomNumber = "302", Ward = WardType.ICU, Status = BedStatus.Available },
                new Bed { BedNumber = "ICU-304", RoomNumber = "302", Ward = WardType.ICU, Status = BedStatus.Available },
                new Bed { BedNumber = "ICU-305", RoomNumber = "303", Ward = WardType.ICU, Status = BedStatus.Available },
                new Bed { BedNumber = "ICU-306", RoomNumber = "303", Ward = WardType.ICU, Status = BedStatus.Occupied },

                new Bed { BedNumber = "ER-001", RoomNumber = "ER1", Ward = WardType.Emergency, Status = BedStatus.Available },
                new Bed { BedNumber = "ER-002", RoomNumber = "ER1", Ward = WardType.Emergency, Status = BedStatus.Cleaning },
                new Bed { BedNumber = "ER-003", RoomNumber = "ER2", Ward = WardType.Emergency, Status = BedStatus.Available },
                new Bed { BedNumber = "ER-004", RoomNumber = "ER2", Ward = WardType.Emergency, Status = BedStatus.Available },
                new Bed { BedNumber = "ER-005", RoomNumber = "ER3", Ward = WardType.Emergency, Status = BedStatus.Available },
                new Bed { BedNumber = "ER-006", RoomNumber = "ER3", Ward = WardType.Emergency, Status = BedStatus.Occupied }
            };

            foreach (var b in beds)
            {
                if (!context.Beds.Any(x => x.BedNumber == b.BedNumber))
                {
                    context.Beds.Add(b);
                }
            }
            context.SaveChanges();

            // 2. Add some dummy admissions if none exist
            if (!context.Patients.Any())
            {
                var patients = new Patient[]
                {
                    new Patient { Name = "John Doe", Age = 45, Gender = "Male", ContactNumber = "1234567890", EmergencyContact = "0987654321", MedicalCondition = "Flu" },
                    new Patient { Name = "Jane Smith", Age = 32, Gender = "Female", ContactNumber = "1112223333", EmergencyContact = "4445556666", MedicalCondition = "Surgery Recovery" }
                };
                context.Patients.AddRange(patients);
                context.SaveChanges();

                var admissions = new Admission[]
                {
                    new Admission { 
                        PatientId = patients[0].Id, 
                        BedId = context.Beds.FirstOrDefault(b => b.BedNumber == "GEN-103")?.Id ?? 0, 
                        AdmissionDate = DateTime.UtcNow.AddDays(-2), 
                        PredictedDischargeDate = DateTime.UtcNow.AddDays(1) 
                    },
                    new Admission { 
                        PatientId = patients[1].Id, 
                        BedId = context.Beds.FirstOrDefault(b => b.BedNumber == "ICU-302")?.Id ?? 0, 
                        AdmissionDate = DateTime.UtcNow.AddDays(-1), 
                        PredictedDischargeDate = DateTime.UtcNow.AddDays(5) 
                    }
                };

                // Filter out any where bed wasn't found (shouldn't happen if seeded correctly)
                context.Admissions.AddRange(admissions.Where(a => a.BedId != 0));
                context.SaveChanges();
            }
            // 3. Add Waiting List entries if none exist
            if (!context.WaitingList.Any())
            {
                var wlEntry = new WaitingListEntry
                {
                    PatientName = "Michael Brown",
                    Age = 60,
                    Gender = "Male",
                    ContactNumber = "5556667777",
                    MedicalCondition = "Cardiac Arrest Recovery",
                    AddedDate = DateTime.UtcNow.AddHours(-4),
                    PriorityScore = 15,
                    PreferredBedId = context.Beds.FirstOrDefault(b => b.BedNumber == "ICU-301")?.Id,
                    BedLocation = "ICU-301"
                };
                context.WaitingList.Add(wlEntry);
                context.SaveChanges();
            }
        }
    }
}
