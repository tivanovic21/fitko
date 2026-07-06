namespace Fitko.Data.Models;

public class ActivityHistoryItem
{
    public int ActivityId { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; }
    public string ActivityTypeCode { get; set; } = string.Empty;
    public string ActivityTypeName { get; set; } = string.Empty;
    public string MetricTypeCode { get; set; } = string.Empty;
    public decimal MetricValue { get; set; }
    public int Points { get; set; }
}
