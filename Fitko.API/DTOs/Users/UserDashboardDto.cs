using Fitko.API.DTOs.Activities;

namespace Fitko.API.DTOs.Users;

public class UserDashboardDto
{
    public string UserId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int TotalPoints { get; set; }
    public IReadOnlyList<ActivityDto> Activities { get; set; } = [];
    public IReadOnlyList<DashboardActivityBreakdownDto> Breakdown { get; set; } = [];
}
