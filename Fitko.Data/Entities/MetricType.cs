namespace Fitko.Data.Entities;

public class MetricType
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public ICollection<ActivityType> ActivityTypes { get; set; } = [];
}
