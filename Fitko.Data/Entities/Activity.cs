namespace Fitko.Data.Entities;

public class Activity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ActivityTypeId { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; }
    public decimal MetricValue { get; set; }
    public int Points { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }

    public User? User { get; set; }
    public ActivityType? ActivityType { get; set; }
}
