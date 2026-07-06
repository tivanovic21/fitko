using Fitko.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fitko.Data.Configurations;

public class ActivityTypeConfiguration : IEntityTypeConfiguration<ActivityType>
{
    public void Configure(EntityTypeBuilder<ActivityType> builder)
    {
        builder.HasKey(activityType => activityType.Id);

        builder.Property(activityType => activityType.Id)
            .ValueGeneratedOnAdd();

        builder.Property(activityType => activityType.Code)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(activityType => activityType.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasOne(activityType => activityType.MetricType)
            .WithMany(metricType => metricType.ActivityTypes)
            .HasForeignKey(activityType => activityType.MetricTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(activityType => activityType.Code)
            .IsUnique();

        builder.HasIndex(activityType => activityType.MetricTypeId);

        builder.HasData(
            new ActivityType { Id = 1, Code = "running", Name = "Running", MetricTypeId = 1, IsActive = true },
            new ActivityType { Id = 2, Code = "walking", Name = "Walking", MetricTypeId = 1, IsActive = true },
            new ActivityType { Id = 3, Code = "cycling", Name = "Cycling", MetricTypeId = 1, IsActive = true },
            new ActivityType { Id = 4, Code = "gym", Name = "Gym", MetricTypeId = 2, IsActive = true },
            new ActivityType { Id = 5, Code = "swimming", Name = "Swimming", MetricTypeId = 2, IsActive = true },
            new ActivityType { Id = 6, Code = "daily_steps", Name = "Daily Steps", MetricTypeId = 3, IsActive = true });
    }
}
