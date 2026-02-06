using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HospitalBedManagement.Data
{
    public static class DbInitializer
    {
        public static void Initialize(HospitalDbContext context)
        {
            // 1. Ensure Database Exists (Non-Destructive)
            context.Database.EnsureCreated();

            // 2. ENFORCE SQL OBJECTS (TRIGGERS / PROCEDURES / VIEWS)
            // Wrap in Try/Catch to avoid "Already Exists" errors if run multiple times
            try { ExecuteSqlObjects(context); } catch { }

            // 3. SEED USERS (Identity)
            if (!context.Users.Any())
            {
                var users = new User[]
                {
                    new User { Username = "admin", Password = "password", FullName="Rajesh Admin", Role = "Admin" },
                    new User { Username = "doc", Password = "password", FullName="Dr. House", Role = "Doctor" },
                    new User { Username = "reception", Password = "password", FullName="Pam Reception", Role = "Reception" }
                };
                context.Users.AddRange(users);
                context.SaveChanges();
            }

            // 4. SEED STAFF (Doctors & Nurses)
            if (!context.Staff.Any())
            {
                SeedStaff(context);
            }

            // 5. SEED BEDS & WARD
            if (!context.Beds.Any())
            {
                SeedBeds(context);
            }
            else if (!context.Beds.Any(b => b.Ward == WardType.Isolation))
            {
                // Add Isolation beds to existing DB
                var newBeds = new List<Bed>();
                for (int i = 1; i <= 10; i++) newBeds.Add(new Bed { BedNumber = $"ISOL-{i:00}", Ward = WardType.Isolation, Status = BedStatus.Available });
                context.Beds.AddRange(newBeds);
                context.SaveChanges();
            }


            // 6. SEED PATIENTS & ADMISSIONS (DISABLED)
            // User requested manual entry. 
            /*
            if (!context.Patients.Any())
            {
                SeedPatientsAndAdmissions(context);
            }
            */
        }

        private static void ExecuteSqlObjects(HospitalDbContext context)
        {
            try 
            {
                // TRIGGERS - Use CREATE OR ALTER to avoid errors if they exist
                context.Database.ExecuteSqlRaw(@"
                    CREATE OR ALTER TRIGGER HBM.trg_PreventDelete_Audit 
                    ON HBM.AuditLogs 
                    INSTEAD OF DELETE 
                    AS 
                    BEGIN 
                        RAISERROR('Deletion from Audit Logs is strictly prohibited!', 16, 1); 
                        ROLLBACK TRANSACTION; 
                    END");

                context.Database.ExecuteSqlRaw(@"
                    CREATE OR ALTER TRIGGER HBM.trg_PreventDelete_Discharged 
                    ON HBM.DischargedPatients 
                    INSTEAD OF DELETE 
                    AS 
                    BEGIN 
                        RAISERROR('Deletion from Archives is strictly prohibited!', 16, 1); 
                        ROLLBACK TRANSACTION; 
                    END");

                // VIEWS - Use CREATE OR ALTER
                context.Database.ExecuteSqlRaw(@"
                    CREATE OR ALTER VIEW HBM.v_BedOccupancy AS
                    SELECT 
                        b.Ward, 
                        COUNT(*) as Total, 
                        SUM(CASE WHEN b.Status = 1 THEN 1 ELSE 0 END) as Occupied,
                        SUM(CASE WHEN b.Status = 0 THEN 1 ELSE 0 END) as Available
                    FROM HBM.Beds b
                    GROUP BY b.Ward
                ");

                context.Database.ExecuteSqlRaw(@"
                    CREATE OR ALTER VIEW HBM.v_DischargedPatients AS
                    SELECT * FROM HBM.DischargedPatients
                ");

                context.Database.ExecuteSqlRaw(@"
                    CREATE OR ALTER VIEW HBM.v_AuditLogs AS
                    SELECT * FROM HBM.AuditLogs
                ");

                context.Database.ExecuteSqlRaw(@"
                    CREATE OR ALTER VIEW HBM.v_ActiveAdmissions AS
                    SELECT 
                        a.Id, 
                        p.Name as PatientName, 
                        b.BedNumber, 
                        a.AdmissionDate, 
                        a.PredictedDischargeDate 
                    FROM HBM.Admissions a
                    JOIN HBM.Patients p ON a.PatientId = p.Id
                    JOIN HBM.Beds b ON a.BedId = b.Id
                    WHERE a.IsDischarged = 0
                ");

                // STORED PROCEDURE
                context.Database.ExecuteSqlRaw(@"
                    CREATE OR ALTER PROCEDURE HBM.sp_GetDoctorPatientCount
                    AS
                    BEGIN
                        SELECT s.Name, COUNT(a.Id) as PatientCount
                        FROM HBM.Staff s
                        JOIN HBM.Admissions a ON s.Id = a.DoctorId
                        WHERE s.Role = 0 AND a.IsDischarged = 0
                        GROUP BY s.Name
                    END
                ");

                // === SCHEMA UPDATES (Manual Migration) ===
                // 1. IsEmergency
                context.Database.ExecuteSqlRaw(@"
                    IF COL_LENGTH('HBM.Patients', 'IsEmergency') IS NULL
                    BEGIN
                        ALTER TABLE HBM.Patients ADD IsEmergency BIT NOT NULL DEFAULT 0;
                    END
                ");

                // 2. BloodGroup (Ensure Exists)
                context.Database.ExecuteSqlRaw(@"
                    IF COL_LENGTH('HBM.Patients', 'BloodGroup') IS NULL
                    BEGIN
                        ALTER TABLE HBM.Patients ADD BloodGroup NVARCHAR(MAX) NULL;
                    END
                ");
                
                // 3. GuardianName
                context.Database.ExecuteSqlRaw(@"
                    IF COL_LENGTH('HBM.Patients', 'GuardianName') IS NULL
                    BEGIN
                        ALTER TABLE HBM.Patients ADD GuardianName NVARCHAR(MAX) NULL;
                    END
                ");

                // 4. Address
                context.Database.ExecuteSqlRaw(@"
                    IF COL_LENGTH('HBM.Patients', 'Address') IS NULL
                    BEGIN
                        ALTER TABLE HBM.Patients ADD Address NVARCHAR(MAX) NULL;
                    END
                ");
            }
            catch (Exception ex)
            {
                // Only log real errors
                Console.WriteLine($"SQL Execution Warning: {ex.Message}");
            }
        }

        private static void SeedStaff(HospitalDbContext context)
        {
            var staff = new List<Staff>();
            var specialties = new[] { "Cardiology", "Neurology", "Orthopedics", "General", "Oncology" };
            
            // Check if Trauma doctors exist
            if (!context.Staff.Any(s => s.Specialty == "Trauma/Accident"))
            {
                var traumaDocs = new[]
                {
                    new Staff { Name = "Dr. Strange", Role = StaffRole.Doctor, Specialty = "Trauma/Accident", EmployeeId = "TRM-001" },
                    new Staff { Name = "Dr. Gray", Role = StaffRole.Doctor, Specialty = "Trauma/Accident", EmployeeId = "TRM-002" },
                    new Staff { Name = "Dr. Shepard", Role = StaffRole.Doctor, Specialty = "Trauma/Accident", EmployeeId = "TRM-003" },
                    new Staff { Name = "Dr. Yang", Role = StaffRole.Doctor, Specialty = "Trauma/Accident", EmployeeId = "TRM-004" },
                    new Staff { Name = "Dr. Hunt", Role = StaffRole.Doctor, Specialty = "Trauma/Accident", EmployeeId = "TRM-005" }
                };
                context.Staff.AddRange(traumaDocs);
            }
            
            // Doctors
            for (int i = 1; i <= 15; i++)
            {
                staff.Add(new Staff
                {
                    Name = $"Dr. {FakerName(i)}",
                    Role = StaffRole.Doctor,
                    Specialty = specialties[new Random(i).Next(specialties.Length)],
                    EmployeeId = $"DOC-{1000+i}"
                });
            }

            // Nurses
            for (int i = 1; i <= 25; i++)
            {
                staff.Add(new Staff
                {
                    Name = $"Nurse {FakerName(i+20)}",
                    Role = StaffRole.Nurse,
                    Specialty = "General Nursing",
                    EmployeeId = $"NUR-{2000+i}"
                });
            }
            context.Staff.AddRange(staff);
            context.SaveChanges();
        }

        private static void SeedBeds(HospitalDbContext context)
        {
            var beds = new List<Bed>();
            // 20 General, 10 ICU, 10 Emergency
            for (int i = 1; i <= 20; i++) beds.Add(new Bed { BedNumber = $"G-{i:00}", Ward = WardType.General, Status = BedStatus.Available });
            for (int i = 1; i <= 10; i++) beds.Add(new Bed { BedNumber = $"ICU-{i:00}", Ward = WardType.ICU, Status = BedStatus.Available });
            // Emergency: 8 (5 Standard + 3 Trauma)
            for (int i = 1; i <= 5; i++) beds.Add(new Bed { BedNumber = $"E-10{i}", Ward = WardType.Emergency, Status = BedStatus.Available });
            // Trauma Beds
            beds.Add(new Bed { BedNumber = "E-106", Ward = WardType.Emergency, Status = BedStatus.Available });
            beds.Add(new Bed { BedNumber = "E-107", Ward = WardType.Emergency, Status = BedStatus.Available });
            beds.Add(new Bed { BedNumber = "E-108", Ward = WardType.Emergency, Status = BedStatus.Available });
            // Add Surgical Beds (Missing in previous version)
            for (int i = 1; i <= 10; i++) beds.Add(new Bed { BedNumber = $"SURG-{i:00}", Ward = WardType.Surgical, Status = BedStatus.Available });
            // Add Isolation Beds (New Feature)
            for (int i = 1; i <= 10; i++) beds.Add(new Bed { BedNumber = $"ISOL-{i:00}", Ward = WardType.Isolation, Status = BedStatus.Available });

            
            context.Beds.AddRange(beds);
            context.SaveChanges();
        }

        private static void SeedPatientsAndAdmissions(HospitalDbContext context)
        {
            var doctors = context.Staff.Where(s => s.Role == StaffRole.Doctor).ToList();
            var nurses = context.Staff.Where(s => s.Role == StaffRole.Nurse).ToList();
            var beds = context.Beds.ToList();
            var rand = new Random();

            var conditions = new[] { "Acute Pneumonia", "Cardiac Arrest", "Fractured Femur", "Severe Migraine", "Appendicitis", "Viral Fever", "Hypertension", "Diabetes Complication" };

            // Create 50 Patients
            for(int i=1; i<=50; i++)
            {
                var p = new Patient
                {
                    FirstName = FakerName(i+100).Split(' ')[0],
                    LastName = FakerName(i+100).Split(' ')[1],
                    Age = rand.Next(10, 90),
                    Gender = i % 2 == 0 ? "Male" : "Female",
                    Address = "123 Random St, City",
                    Phone = "555-01"+i.ToString("00"),
                    MedicalCondition = conditions[rand.Next(conditions.Length)],
                    Status = PatientStatus.Admitted
                };
                context.Patients.Add(p);
                context.SaveChanges(); // to get ID

                // Admit first 30 to beds
                if(i <= 30 && i <= beds.Count)
                {
                    var bed = beds[i-1];
                    bed.Status = BedStatus.Occupied;
                    
                    var doc = doctors[rand.Next(doctors.Count)];
                    var nurse = nurses[rand.Next(nurses.Count)];

                    var adm = new Admission
                    {
                        PatientId = p.Id,
                        BedId = bed.Id,
                        AdmissionDate = DateTime.UtcNow.AddDays(-rand.Next(1, 10)),
                        PredictedDischargeDate = DateTime.UtcNow.AddDays(rand.Next(1, 5)),
                        DoctorId = doc.Id,
                        NurseId = nurse.Id,
                        AssignedDoctor = doc.Name, // Legacy Sync
                        AssignedNurse = nurse.Name // Legacy Sync
                    };
                    context.Admissions.Add(adm);
                    
                    // Log
                    context.AuditLogs.Add(new AuditLog { 
                        Action = "ADMISSION", 
                        Details = $"Seeded Admission for {p.Name}", 
                        EntityType="Admission", 
                        EntityId=adm.PatientId, 
                        Timestamp = DateTime.UtcNow, 
                        PerformedBy="System" 
                    });
                }
                else
                {
                    // Rest are Waitlist or Discharged
                    p.Status = PatientStatus.Registered;
                    context.WaitingList.Add(new WaitingListEntry {
                         PatientName = p.Name,
                         Age = p.Age,
                         Gender = p.Gender,
                         MedicalCondition = p.MedicalCondition,
                         Priority = (PriorityLevel)rand.Next(0, 3),
                         AddedDate = DateTime.UtcNow
                    });
                }
            }
            context.SaveChanges();
        }

        private static string FakerName(int seed)
        {
            var first = new[] { "James", "John", "Robert", "Michael", "William", "David", "Richard", "Joseph", "Thomas", "Charles", "Mary", "Patricia", "Jennifer", "Linda", "Elizabeth", "Barbara", "Susan", "Jessica", "Sarah", "Karen" };
            var last = new[] { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez", "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson" };
            var r = new Random(seed);
            return $"{first[r.Next(first.Length)]} {last[r.Next(last.Length)]}";
        }
    }
}
