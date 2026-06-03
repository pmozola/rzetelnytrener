using Microsoft.EntityFrameworkCore;

namespace ReliableCoach.Application.Infrastructure;

public class CoachDbContext(DbContextOptions<CoachDbContext> options) : DbContext(options)
{
    public virtual DbSet<Domain.Coach> Coaches { get; set; } = null!;
    public virtual DbSet<Domain.Review> Reviews { get; set; } = null!;
    public virtual DbSet<Domain.Reviewer> Reviewers { get; set; } = null!;
    public virtual DbSet<Domain.Platform> Platforms { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new Domain.Configurations.ReviewConfiguration());
        modelBuilder.ApplyConfiguration(new Domain.Configurations.PlatformConfiguration());
    }
}