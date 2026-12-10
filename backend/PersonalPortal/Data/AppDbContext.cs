using Microsoft.EntityFrameworkCore;
using PersonalPortal.Models.Entities;

namespace PersonalPortal.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasIndex(p => p.ProfileKey).IsUnique();
            entity.Property(p => p.ProfileKey).HasMaxLength(100);
            entity.Property(p => p.DisplayName).HasMaxLength(100);
        });
    }
}