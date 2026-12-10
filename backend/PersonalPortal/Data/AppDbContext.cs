using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using PersonalPortal.Models.Entities;

namespace PersonalPortal.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Habit> Habits => Set<Habit>();
    public DbSet<HabitCompletion> HabitCompletions => Set<HabitCompletion>();
    public DbSet<DailyTarotDraw> DailyTarotDraws => Set<DailyTarotDraw>();
    public DbSet<DiceRollLog> DiceRollLogs => Set<DiceRollLog>();
    public DbSet<NewsAdaptationState> NewsAdaptationStates => Set<NewsAdaptationState>();
    public DbSet<NewsFeedback> NewsFeedbacks => Set<NewsFeedback>();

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

        var dictComparer = new ValueComparer<Dictionary<string, double>>(
            (d1, d2) => JsonSerializer.Serialize(d1, (JsonSerializerOptions?)null) ==
                        JsonSerializer.Serialize(d2, (JsonSerializerOptions?)null),
            d => JsonSerializer.Serialize(d, (JsonSerializerOptions?)null).GetHashCode(),
            d => new Dictionary<string, double>(d, StringComparer.OrdinalIgnoreCase));

        modelBuilder.Entity<NewsAdaptationState>(entity =>
        {
            entity.HasIndex(a => a.ProfileKey).IsUnique();
            entity.Property(a => a.ProfileKey).HasMaxLength(100);

            entity.Property(a => a.CategoryAdjustments)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => DeserializeDict(v))
                .Metadata.SetValueComparer(dictComparer);

            entity.Property(a => a.SourceAdjustments)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => DeserializeDict(v))
                .Metadata.SetValueComparer(dictComparer);

            entity.Property(a => a.KeywordAdjustments)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => DeserializeDict(v))
                .Metadata.SetValueComparer(dictComparer);
        });

        modelBuilder.Entity<NewsFeedback>(entity =>
        {
            entity.HasIndex(f => new { f.ProfileKey, f.ArticleId }).IsUnique();
            entity.Property(f => f.ProfileKey).HasMaxLength(100);
            entity.Property(f => f.ArticleId).HasMaxLength(100);
            entity.Property(f => f.Title).HasMaxLength(300);
            entity.Property(f => f.SourceName).HasMaxLength(100);
            entity.Property(f => f.Category).HasMaxLength(50);
        });
    }

    private static Dictionary<string, double> DeserializeDict(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

        var parsed = JsonSerializer.Deserialize<Dictionary<string, double>>(json);
        return parsed == null
            ? new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, double>(parsed, StringComparer.OrdinalIgnoreCase);
    }
}