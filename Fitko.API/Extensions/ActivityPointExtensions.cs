namespace Fitko.API.Extensions;

public static class ActivityPointExtensions
{
    public static int CalculatePoints(this string activityTypeCode, decimal metricValue)
    {
        return activityTypeCode switch
        {
            "running" => (int)Math.Floor(metricValue * 100),
            "walking" => (int)Math.Floor(metricValue * 50),
            "cycling" => (int)Math.Floor(metricValue * 25),
            "swimming" => (int)Math.Floor(metricValue / 60) * 15,
            "gym" => (int)Math.Floor(metricValue / 60) * 5,
            "daily_steps" => (int)Math.Floor(metricValue / 100),
            _ => 0
        };
    }
}
