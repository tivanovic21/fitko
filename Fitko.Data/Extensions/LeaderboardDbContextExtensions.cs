using Fitko.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Fitko.Data.Extensions;

public static class LeaderboardDbContextExtensions
{
    public static async Task<List<LeaderboardUserTotal>> GetLeaderboardUserTotalsAsync(
        this FitkoDbContext dbContext,
        DateTimeOffset? fromUtc = null)
    {
        var users = await dbContext.Users
            .Include(user => user.Activities)
            .AsNoTracking()
            .ToListAsync();

        return users
            .Select(user => new LeaderboardUserTotal
            {
                UserId = user.Uid ?? string.Empty,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                TotalPoints = user.Activities
                    .Where(activity => fromUtc is null || activity.OccurredAtUtc >= fromUtc)
                    .Sum(activity => activity.Points)
            })
            .OrderByDescending(user => user.TotalPoints)
            .ThenBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .ThenBy(user => user.UserId)
            .ToList();
    }

    public static async Task<List<LeaderboardUserActivityPoint>> GetLeaderboardUserActivityPointsAsync(
        this FitkoDbContext dbContext,
        DateTimeOffset? fromUtc = null)
    {
        var activityPoints = await dbContext.Activities
            .Include(activity => activity.User)
            .AsNoTracking()
            .Select(activity => new LeaderboardUserActivityPoint
            {
                UserId = activity.User != null ? activity.User.Uid : string.Empty,
                OccurredAtUtc = activity.OccurredAtUtc,
                Points = activity.Points
            })
            .ToListAsync();

        return activityPoints
            .Where(activity => fromUtc is null || activity.OccurredAtUtc >= fromUtc)
            .ToList();
    }
}
