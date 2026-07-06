namespace Fitko.API.Messaging.Leaderboard;

public class GetLeaderboardResponse : ResponseBase
{
    public IReadOnlyList<LeaderboardItem> Users { get; set; } = [];
}
