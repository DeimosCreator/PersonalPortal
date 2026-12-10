using Microsoft.EntityFrameworkCore;
using PersonalPortal.Models.Entities;

namespace PersonalPortal.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Habit> Habits => Set<Habit>();
    public DbSet<HabitCompletion> HabitCompletions => Set<HabitCompletion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasIndex(p => p.ProfileKey).IsUnique();
            entity.Property(p => p.ProfileKey).HasMaxLength(100);
            entity.Property(p => p.DisplayName).HasMaxLength(100);
        });

        modelBuilder.Entity<Habit>(entity =>
        {
            entity.HasIndex(h => h.ProfileKey);
            entity.Property(h => h.ProfileKey).HasMaxLength(100);
            entity.Property(h => h.Title).HasMaxLength(120);
            entity.Property(h => h.Category).HasMaxLength(50);
            entity.Property(h => h.Color).HasMaxLength(20);

            entity.HasMany(h => h.Completions)
                .WithOne(c => c.Habit)
                .HasForeignKey(c => c.HabitId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HabitCompletion>(entity =>
        {
            entity.HasIndex(c => new { c.HabitId, c.CompletedDate }).IsUnique();
        });
    }
}