using Fitko.Data.Entities;
using Fitko.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Fitko.Data.Extensions;

public static class ActivityDbContextExtensions
{
    public static Task<ActivityType?> FindActivityTypeByCodeAsync(
        this FitkoDbContext dbContext,
        string code)
    {
        return dbContext.ActivityTypes.FirstOrDefaultAsync(activityType => activityType.Code == code);
    }

    public static async Task<Activity> CreateActivityAsync(
        this FitkoDbContext dbContext,
        int userId,
        int activityTypeId,
        DateTimeOffset occurredAtUtc,
        decimal metricValue,
        int points)
    {
        var activity = new Activity
        {
            UserId = userId,
            ActivityTypeId = activityTypeId,
            OccurredAtUtc = occurredAtUtc,
            MetricValue = metricValue,
            Points = points,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        dbContext.Activities.Add(activity);
        await dbContext.SaveChangesAsync();

        return activity;
    }

    public static async Task<List<ActivityHistoryItem>> GetUserActivityHistoryAsync(
        this FitkoDbContext dbContext,
        int userId)
    {
        var activities = await dbContext.Activities
            .Where(activity => activity.UserId == userId)
            .Select(activity => new ActivityHistoryItem
            {
                ActivityId = activity.Id,
                OccurredAtUtc = activity.OccurredAtUtc,
                ActivityTypeCode = activity.ActivityType != null ? activity.ActivityType.Code : string.Empty,
                ActivityTypeName = activity.ActivityType != null ? activity.ActivityType.Name : "Unknown activity",
                MetricTypeCode = activity.ActivityType != null && activity.ActivityType.MetricType != null
                    ? activity.ActivityType.MetricType.Code
                    : "unknown",
                MetricValue = activity.MetricValue,
                Points = activity.Points
            })
            .ToListAsync();

        return activities
            .OrderByDescending(activity => activity.OccurredAtUtc)
            .ThenByDescending(activity => activity.ActivityId)
            .ToList();
    }
}
