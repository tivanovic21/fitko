namespace Fitko.API.Messaging.Activities.GetUserActivities;

public class UserActivityItem
{
    public int ActivityId { get; set; }
    public string DateTime { get; set; } = string.Empty;
    public string Sport { get; set; } = string.Empty;
    public string SportName { get; set; } = string.Empty;
    public string MetricType { get; set; } = string.Empty;
    public decimal MetricValue { get; set; }
    public int Points { get; set; }
}
