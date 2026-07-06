using Fitko.API.Messaging.Activities.GetUserActivities;

namespace Fitko.API.Messaging.Users;

public class GetUserDashboardResponse : ResponseBase
{
    public string UserId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int TotalPoints { get; set; }
    public IReadOnlyList<UserActivityItem> Activities { get; set; } = [];
    public IReadOnlyList<DashboardActivityBreakdown> Breakdown { get; set; } = [];
}
