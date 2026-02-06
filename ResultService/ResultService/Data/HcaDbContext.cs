using Microsoft.EntityFrameworkCore;
using ResultService.Models;

namespace ResultService.Data
{
    // DbContext represents a session with the database
    public class HcaDbContext : DbContext
    {
        // Constructor: receives database configuration from Program.cs
        public HcaDbContext(DbContextOptions<HcaDbContext> options)
            : base(options)
        {
        }

        // DbSet = Database Table for Patients
        public DbSet<Patient> Patients { get; set; }

        // DbSet = Database Table for Lab Results
        public DbSet<LabResult> LabResults { get; set; }

        // Used to configure database rules and relationships
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Set PatientId as Primary Key for Patient table
            modelBuilder.Entity<Patient>()
                .HasKey(p => p.PatientId);

            // Set ResultId as Primary Key for LabResult table
            modelBuilder.Entity<LabResult>()
                .HasKey(r => r.ResultId);

            // Configure relationship:
            // One Patient can have many LabResults
            modelBuilder.Entity<LabResult>()
                .HasOne(r => r.Patient)       // Each LabResult has one Patient
                .WithMany(p => p.LabResults) // Patient can have many LabResults
                .HasForeignKey(r => r.PatientId); // PatientId is the Foreign Key
        }
    }
}
