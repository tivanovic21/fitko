using Fitko.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fitko.Data.Configurations;

public class ActivityConfiguration : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.HasKey(activity => activity.Id);

        builder.Property(activity => activity.Id)
            .ValueGeneratedOnAdd();

        builder.Property(activity => activity.MetricValue)
            .HasPrecision(10, 3);

        builder.HasOne(activity => activity.User)
            .WithMany(user => user.Activities)
            .HasForeignKey(activity => activity.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(activity => activity.ActivityType)
            .WithMany(activityType => activityType.Activities)
            .HasForeignKey(activity => activity.ActivityTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(activity => activity.UserId);
        builder.HasIndex(activity => activity.ActivityTypeId);
        builder.HasIndex(activity => activity.OccurredAtUtc);
    }
}
