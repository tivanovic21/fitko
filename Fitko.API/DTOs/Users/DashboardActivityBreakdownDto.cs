namespace Fitko.API.DTOs.Users;

public class DashboardActivityBreakdownDto
{
    public string Sport { get; set; } = string.Empty;
    public string SportName { get; set; } = string.Empty;
    public int ActivityCount { get; set; }
    public decimal TotalMetricValue { get; set; }
    public int TotalPoints { get; set; }
}
