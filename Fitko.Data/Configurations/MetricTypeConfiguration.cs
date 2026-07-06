using Fitko.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fitko.Data.Configurations;

public class MetricTypeConfiguration : IEntityTypeConfiguration<MetricType>
{
    public void Configure(EntityTypeBuilder<MetricType> builder)
    {
        builder.HasKey(metricType => metricType.Id);

        builder.Property(metricType => metricType.Id)
            .ValueGeneratedOnAdd();

        builder.Property(metricType => metricType.Code)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(metricType => metricType.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(metricType => metricType.Code)
            .IsUnique();

        builder.HasData(
            new MetricType { Id = 1, Code = "distance", Name = "Distance" },
            new MetricType { Id = 2, Code = "duration", Name = "Duration" },
            new MetricType { Id = 3, Code = "count", Name = "Count" });
    }
}
