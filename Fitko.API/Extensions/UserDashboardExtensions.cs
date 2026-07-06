using Fitko.API.Messaging;
using Fitko.API.Messaging.Users;
using Fitko.Data;
using Fitko.Data.Extensions;

namespace Fitko.API.Extensions;

public static class UserDashboardExtensions
{
    public static async Task<GetUserDashboardResponse> GetUserDashboardAsync(
        this string userId,
        FitkoDbContext dbContext)
    {
        var user = await dbContext.FindUserByUidAsync(userId);
        if (user is null)
        {
            return new GetUserDashboardResponse
            {
                Status = ResponseStatus.NotFound,
                Message = "User was not found."
            };
        }

        var activities = await dbContext.GetUserActivityHistoryAsync(user.Id);
        var activityItems = activities.Select(ActivityRequestExtensions.ToUserActivityItem).ToList();
        var breakdown = activityItems
            .GroupBy(activity => new { activity.Sport, activity.SportName })
            .Select(group => new DashboardActivityBreakdown
            {
                Sport = group.Key.Sport,
                SportName = group.Key.SportName,
                ActivityCount = group.Count(),
                TotalMetricValue = group.Sum(activity => activity.MetricValue),
                TotalPoints = group.Sum(activity => activity.Points)
            })
            .OrderByDescending(item => item.TotalPoints)
            .ThenBy(item => item.SportName)
            .ToList();

        return new GetUserDashboardResponse
        {
            Success = true,
            Status = ResponseStatus.Success,
            UserId = user.Uid ?? string.Empty,
            FirstName = user.FirstName ?? string.Empty,
            LastName = user.LastName ?? string.Empty,
            TotalPoints = activityItems.Sum(activity => activity.Points),
            Activities = activityItems,
            Breakdown = breakdown
        };
    }
}
