using GolfProgress.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GolfProgress.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Round> Rounds => Set<Round>();
    public DbSet<Hole> Holes => Set<Hole>();
    public DbSet<Shot> Shots => Set<Shot>();
    public DbSet<BenchmarkValue> BenchmarkValues => Set<BenchmarkValue>();
    public DbSet<Drill> Drills => Set<Drill>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Saves enums as strings in the database instead of integers
        modelBuilder.Entity<Shot>().Property(s => s.Lie).HasConversion<string>();
        modelBuilder.Entity<Shot>().Property(s => s.Category).HasConversion<string>();
        modelBuilder.Entity<BenchmarkValue>().Property(b => b.Lie).HasConversion<string>();
        modelBuilder.Entity<Drill>().Property(d => d.Category).HasConversion<string>();
        
        // Set precision for decimal properties
        modelBuilder.Entity<User>().Property(u => u.Handicap).HasPrecision(4, 1);
        modelBuilder.Entity<Round>().Property(r => r.HandicapAtTime).HasPrecision(4, 1);
        modelBuilder.Entity<Shot>().Property(s => s.DistanceToHoleM).HasPrecision(6, 1);
        modelBuilder.Entity<BenchmarkValue>().Property(b => b.ExpectedStrokes).HasPrecision(5, 3);
        modelBuilder.Entity<BenchmarkValue>().Property(b => b.DistanceM).HasPrecision(6, 1);
        
        // Set unique constraints
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Hole>().HasIndex(h => new { h.RoundId, h.HoleNumber }).IsUnique();
        modelBuilder.Entity<Shot>().HasIndex(s => new { s.HoleId, s.ShotNumber }).IsUnique();
        modelBuilder.Entity<BenchmarkValue>()
            .HasIndex(b => new { b.HandicapLevel, b.Lie, b.DistanceM }).IsUnique();
        
        // Seed the PGA Tour baseline
        modelBuilder.Entity<BenchmarkValue>().HasData(BenchmarkData.All());
    }
}