using Fitko.API.DTOs.Leaderboard;
using Fitko.API.Extensions;
using Fitko.Data;
using Microsoft.AspNetCore.Mvc;

namespace Fitko.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaderboardController(FitkoDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string period = "all")
    {
        var normalizedPeriod = string.Equals(period, "last7days", StringComparison.OrdinalIgnoreCase)
            ? "last7days"
            : "all";
        var response = await dbContext.GetLeaderboardAsync(normalizedPeriod);
        var leaderboard = response.Users.Select(user => new LeaderboardItemDto
        {
            Rank = user.Rank,
            UserId = user.UserId,
            FirstName = user.FirstName,
            LastName = user.LastName,
            TotalPoints = user.TotalPoints,
            PreviousRank = user.PreviousRank,
            RankChange = user.RankChange,
            Trend = user.Trend.Select(point => new LeaderboardRankPointDto
            {
                Label = point.Label,
                Rank = point.Rank
            }).ToList()
        });

        return Ok(leaderboard);
    }
}
