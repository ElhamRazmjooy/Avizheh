using Microsoft.EntityFrameworkCore;
using NotificationSystem.Domain.Entities;

namespace NotificationSystem.Infrastructure.Persistence
{
    public class NotificationDbContext(DbContextOptions<NotificationDbContext> options) : DbContext(options)
    {
        public DbSet<NotificationEntity> Notifications { get; set; }
        public DbSet<NotificationAttemptEntity> NotificationAttempts { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<NotificationEntity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasMany(x => x.Attempts)
                    .WithOne()
                    .HasForeignKey(x => x.NotificationId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(x => x.Title).IsRequired();
                entity.Property(x => x.Message).IsRequired();
                entity.Property(x => x.Receiver).IsRequired();

            });
            modelBuilder.Entity<NotificationAttemptEntity>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.AttemptDate).IsRequired();
            });
        }
    }
}
