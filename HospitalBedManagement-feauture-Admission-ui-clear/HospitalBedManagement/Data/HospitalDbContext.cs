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
        public DbSet<WaitingListEntry> WaitingList { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed some beds
            modelBuilder.Entity<Bed>().HasData(
                new Bed { Id = 1, BedNumber = "B101", RoomNumber = "101", Ward = WardType.General, Status = BedStatus.Available },
                new Bed { Id = 2, BedNumber = "B102", RoomNumber = "101", Ward = WardType.General, Status = BedStatus.Available },
                new Bed { Id = 3, BedNumber = "B201", RoomNumber = "201", Ward = WardType.ICU, Status = BedStatus.Available },
                new Bed { Id = 4, BedNumber = "B202", RoomNumber = "201", Ward = WardType.ICU, Status = BedStatus.Available },
                new Bed { Id = 5, BedNumber = "E101", RoomNumber = "ER-1", Ward = WardType.Emergency, Status = BedStatus.Available }
            );
        }
    }
}
