using Microsoft.AspNetCore.Mvc;
using HospitalBedManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalBedManagement.Controllers
{
    public class RepairController : Controller
    {
        private readonly HospitalDbContext _context;

        public RepairController(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<string> FixUsers()
        {
            try
            {
                // FORCE CREATE TABLE
                await _context.Database.ExecuteSqlRawAsync(@"
                    IF OBJECT_ID('Users', 'U') IS NULL
                    BEGIN
                        CREATE TABLE Users (
                            Id INT PRIMARY KEY IDENTITY(1,1),
                            Username NVARCHAR(50) NOT NULL UNIQUE,
                            Password NVARCHAR(100) NOT NULL,
                            FullName NVARCHAR(100) NOT NULL,
                            Role NVARCHAR(20) NOT NULL
                        );
                    END
                ");

                // FORCE SEED
                if (!await _context.Users.AnyAsync())
                {
                    _context.Users.AddRange(
                        new Models.User { Username = "doc", Password = "doc", FullName = "Dr. John Doe", Role = "Doctor" },
                        new Models.User { Username = "admin", Password = "admin", FullName = "Admin Sarah", Role = "Admin" },
                        new Models.User { Username = "Rajesh", Password = "Rajesh@5141", FullName = "Rajesh", Role = "Admin" }
                    );
                    await _context.SaveChangesAsync();
                    return "Users table created and seeded successfully!";
                }

                return "Users table exists. Data verification passed.";

            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}\nStack: {ex.StackTrace}";
            }
        }

        public async Task<string> FixDatabase()
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync(@"
                    -- Ensure Schema Exists
                    IF SCHEMA_ID('HBM') IS NULL
                    BEGIN
                        EXEC('CREATE SCHEMA [HBM]');
                    END

                    IF OBJECT_ID('[HBM].[PatientLogs]', 'U') IS NULL
                    BEGIN
                        CREATE TABLE [HBM].[PatientLogs] (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            PatientId INT,
                            PatientName NVARCHAR(MAX),
                            Event NVARCHAR(MAX),
                            Details NVARCHAR(MAX),
                            Timestamp DATETIME2
                        );
                    END
                    
                    
                    -- Update DischargedPatients Table Schema
                    -- Strategy: If column missing, DROP and RECREATE (Safe since we cleared data)
                    
                    
                    
                    
                    -- Update DischargedPatients Table Schema
                    -- Note: Schema updates for existing tables handled via manual script or fresh DB.
                    
                    IF OBJECT_ID('[HBM].[DischargedPatients]', 'U') IS NULL
                    BEGIN
                        CREATE TABLE [HBM].[DischargedPatients] (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            AdmissionId INT, 
                            PatientId INT NULL,
                            PatientName NVARCHAR(MAX),
                            Age INT,
                            Gender NVARCHAR(MAX),
                            AdmissionDate DATETIME2,
                            DischargeDate DATETIME2,
                            MedicalCondition NVARCHAR(MAX),
                            BedNumber NVARCHAR(MAX),
                            Notes NVARCHAR(MAX)
                        );
                    END
                ");
                return "Database repaired: PatientLogs checked, DischargedPatients creation attempted (if missing).";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
        public async Task<string> ClearTransactionalData()
        {
            try
            {
                // 1. Delete Foreign Keys first (Admissions)
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM [HBM].[Admissions]");
                
                // 2. Delete Dependent Tables (Disable triggers to allow wipe)
                await _context.Database.ExecuteSqlRawAsync(@"
                    DISABLE TRIGGER ALL ON [HBM].[DischargedPatients];
                    DELETE FROM [HBM].[DischargedPatients];
                    ENABLE TRIGGER ALL ON [HBM].[DischargedPatients];
                ");

                // Clear Audit Logs (Also has trigger)
                await _context.Database.ExecuteSqlRawAsync(@"
                    DISABLE TRIGGER ALL ON [HBM].[AuditLogs];
                    DELETE FROM [HBM].[AuditLogs];
                    ENABLE TRIGGER ALL ON [HBM].[AuditLogs];
                ");

                await _context.Database.ExecuteSqlRawAsync("DELETE FROM [HBM].[PatientLogs]");
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM [HBM].[WaitingList]");

                // 3. Delete Master Table (Patients)
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM [HBM].[Patients]");

                // 4. Reset Infrastructure (Beds) - Set all to Available (0)
                await _context.Database.ExecuteSqlRawAsync("UPDATE [HBM].[Beds] SET Status = 0, LastStatusUpdate = GETDATE()");

                return "All transactional data (Patients, Admissions, Logs, Waitlist, Audits) cleared. Beds reset.";
            }
            catch (Exception ex)
            {
                return $"Error clearing data: {ex.Message}";
            }
        }
    }
}
