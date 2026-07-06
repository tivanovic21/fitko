using Fitko.API.Messaging;
using Fitko.API.Messaging.Leaderboard;
using Fitko.Data;
using Fitko.Data.Extensions;
using Fitko.Data.Models;
using System.Globalization;

namespace Fitko.API.Extensions;

public static class LeaderboardResponseExtensions
{
    public static async Task<GetLeaderboardResponse> GetLeaderboardAsync(
        this FitkoDbContext dbContext,
        string period = "all")
    {
        var fromUtc = GetPeriodStartUtc(period);
        var users = await dbContext.GetLeaderboardUserTotalsAsync(fromUtc);
        var activityPoints = await dbContext.GetLeaderboardUserActivityPointsAsync(fromUtc);
        var previousRanks = GetPreviousRanks(users, activityPoints);
        var rankTrends = GetRankTrends(users, activityPoints);

        var leaderboard = users
            .Select((user, index) => new LeaderboardItem
            {
                Rank = index + 1,
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                TotalPoints = user.TotalPoints,
                PreviousRank = previousRanks.GetValueOrDefault(user.UserId),
                RankChange = previousRanks.TryGetValue(user.UserId, out var previousRank)
                    ? previousRank - (index + 1)
                    : 0,
                Trend = rankTrends.GetValueOrDefault(user.UserId, [])
            })
            .ToList();

        return new GetLeaderboardResponse
        {
            Success = true,
            Status = ResponseStatus.Success,
            Users = leaderboard
        };
    }

    private static DateTimeOffset? GetPeriodStartUtc(string period)
    {
        if (!string.Equals(period, "last7days", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var startDate = DateOnly.FromDateTime(DateTimeOffset.UtcNow.UtcDateTime).AddDays(-6);
        return new DateTimeOffset(startDate.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
    }

    private static Dictionary<string, int> GetPreviousRanks(
        IReadOnlyList<LeaderboardUserTotal> users,
        IReadOnlyList<LeaderboardUserActivityPoint> activityPoints)
    {
        if (activityPoints.Count == 0)
        {
            return RankUsers(users, new Dictionary<string, int>())
                .ToDictionary(item => item.UserId, item => item.Rank);
        }

        var latestActivityDate = activityPoints
            .Select(point => DateOnly.FromDateTime(point.OccurredAtUtc.UtcDateTime))
            .Max();

        var totals = activityPoints
            .Where(point => DateOnly.FromDateTime(point.OccurredAtUtc.UtcDateTime) < latestActivityDate)
            .GroupBy(point => point.UserId)
            .ToDictionary(group => group.Key, group => group.Sum(point => point.Points));

        return RankUsers(users, totals)
            .ToDictionary(item => item.UserId, item => item.Rank);
    }

    private static Dictionary<string, IReadOnlyList<LeaderboardRankPoint>> GetRankTrends(
        IReadOnlyList<LeaderboardUserTotal> users,
        IReadOnlyList<LeaderboardUserActivityPoint> activityPoints)
    {
        var dates = activityPoints
            .Select(point => DateOnly.FromDateTime(point.OccurredAtUtc.UtcDateTime))
            .Distinct()
            .Order()
            .TakeLast(7)
            .ToList();

        var trends = users.ToDictionary(
            user => user.UserId,
            _ => (IReadOnlyList<LeaderboardRankPoint>)[]);

        if (dates.Count == 0)
        {
            return trends;
        }

        var mutableTrends = users.ToDictionary(
            user => user.UserId,
            _ => new List<LeaderboardRankPoint>());

        foreach (var date in dates)
        {
            var totals = activityPoints
                .Where(point => DateOnly.FromDateTime(point.OccurredAtUtc.UtcDateTime) <= date)
                .GroupBy(point => point.UserId)
                .ToDictionary(group => group.Key, group => group.Sum(point => point.Points));

            foreach (var rankedUser in RankUsers(users, totals))
            {
                mutableTrends[rankedUser.UserId].Add(new LeaderboardRankPoint
                {
                    Label = date.ToString("MMM d", CultureInfo.InvariantCulture),
                    Rank = rankedUser.Rank
                });
            }
        }

        return mutableTrends.ToDictionary(
            pair => pair.Key,
            pair => (IReadOnlyList<LeaderboardRankPoint>)pair.Value);
    }

    private static List<RankedUser> RankUsers(
        IReadOnlyList<LeaderboardUserTotal> users,
        IReadOnlyDictionary<string, int> totals)
    {
        return users
            .Select(user => new
            {
                user.UserId,
                user.FirstName,
                user.LastName,
                TotalPoints = totals.GetValueOrDefault(user.UserId)
            })
            .OrderByDescending(user => user.TotalPoints)
            .ThenBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .ThenBy(user => user.UserId)
            .Select((user, index) => new RankedUser(user.UserId, index + 1))
            .ToList();
    }

    private sealed record RankedUser(string UserId, int Rank);
}
