using Fitko.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fitko.Data;

public class FitkoDbContext(DbContextOptions<FitkoDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<MetricType> MetricTypes => Set<MetricType>();
    public DbSet<ActivityType> ActivityTypes => Set<ActivityType>();
    public DbSet<Activity> Activities => Set<Activity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FitkoDbContext).Assembly);
    }
}
