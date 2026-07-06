namespace Fitko.Data.Entities;

public class ActivityType
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int MetricTypeId { get; set; }
    public bool IsActive { get; set; } = true;

    public MetricType? MetricType { get; set; }
    public ICollection<Activity> Activities { get; set; } = [];
}
