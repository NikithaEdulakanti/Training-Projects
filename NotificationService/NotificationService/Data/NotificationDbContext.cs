using Microsoft.EntityFrameworkCore;
using NotificationService.Models;

namespace NotificationService.Data
{
    // DbContext for Notification Service database
    public class NotificationDbContext : DbContext
    {
        // Constructor receives database configuration
        public NotificationDbContext(DbContextOptions<NotificationDbContext> options)
            : base(options)
        {
        }

        // DbSet represents Notifications table
        public DbSet<Notification> Notifications { get; set; }

        // Used to configure table rules and defaults
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Set NotificationId as Primary Key
            modelBuilder.Entity<Notification>()
                .HasKey(n => n.NotificationId);

            // Set default value for CreatedAt column
            // GETDATE() is a SQL Server function
            modelBuilder.Entity<Notification>()
                .Property(n => n.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}

