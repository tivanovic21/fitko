namespace Fitko.Data.Models;

public class LeaderboardUserActivityPoint
{
    public string UserId { get; set; } = string.Empty;
    public DateTimeOffset OccurredAtUtc { get; set; }
    public int Points { get; set; }
}
