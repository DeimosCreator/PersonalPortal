using Microsoft.EntityFrameworkCore;
using PersonalPortal.Models.Entities;

namespace PersonalPortal.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Habit> Habits => Set<Habit>();
    public DbSet<HabitCompletion> HabitCompletions => Set<HabitCompletion>();
    public DbSet<DailyTarotDraw> DailyTarotDraws => Set<DailyTarotDraw>();
    public DbSet<DiceRollLog> DiceRollLogs => Set<DiceRollLog>();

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

        modelBuilder.Entity<DailyTarotDraw>(entity =>
        {
            entity.HasIndex(t => new { t.ProfileKey, t.Date }).IsUnique();
            entity.Property(t => t.ProfileKey).HasMaxLength(100);
            entity.Property(t => t.CardId).HasMaxLength(50);
            entity.Property(t => t.CardName).HasMaxLength(100);
            entity.Property(t => t.ArcanaNumber).HasMaxLength(20);
            entity.Property(t => t.Meaning).HasMaxLength(500);
            entity.Property(t => t.Advice).HasMaxLength(300);
        });

        modelBuilder.Entity<DiceRollLog>(entity =>
        {
            entity.HasIndex(d => new { d.ProfileKey, d.Date });
            entity.Property(d => d.ProfileKey).HasMaxLength(100);
            entity.Property(d => d.Interpretation).HasMaxLength(200);
        });
    }
}