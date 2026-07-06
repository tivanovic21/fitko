namespace Fitko.API.DTOs.Leaderboard;

public class LeaderboardItemDto
{
    public int Rank { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int TotalPoints { get; set; }
    public int? PreviousRank { get; set; }
    public int RankChange { get; set; }
    public IReadOnlyList<LeaderboardRankPointDto> Trend { get; set; } = [];
}
