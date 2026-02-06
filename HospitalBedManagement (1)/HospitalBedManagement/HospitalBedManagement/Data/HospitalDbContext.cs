using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Models;

namespace HospitalBedManagement.Data
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options) : base(options) { }

        public DbSet<Bed> Beds { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Admission> Admissions { get; set; }
        public DbSet<DischargedPatient> DischargedPatients { get; set; }
        public DbSet<PatientLog> PatientLogs { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<WaitingListEntry> WaitingList { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Staff> Staff { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // 1. Set Default Schema
            modelBuilder.HasDefaultSchema("HBM");

            // 2. Configure Admission Relationships
            modelBuilder.Entity<Admission>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.DoctorAdmissions)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Admission>()
                .HasOne(a => a.Nurse)
                .WithMany(n => n.NurseAdmissions)
                .HasForeignKey(a => a.NurseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
