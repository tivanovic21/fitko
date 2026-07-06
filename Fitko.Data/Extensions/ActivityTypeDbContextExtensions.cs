using Fitko.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Fitko.Data.Extensions;

public static class ActivityTypeDbContextExtensions
{
    public static Task<List<ActivityTypeSummary>> GetActiveActivityTypesAsync(this FitkoDbContext dbContext)
    {
        return dbContext.ActivityTypes
            .Where(activityType => activityType.IsActive)
            .OrderBy(activityType => activityType.Name)
            .Select(activityType => new ActivityTypeSummary
            {
                Code = activityType.Code,
                Name = activityType.Name,
                MetricTypeCode = activityType.MetricType != null ? activityType.MetricType.Code : "unknown",
                MetricTypeName = activityType.MetricType != null ? activityType.MetricType.Name : "Unknown"
            })
            .ToListAsync();
    }
}
