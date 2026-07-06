using Fitko.API.Messaging;
using Fitko.API.Messaging.ActivityTypes;
using Fitko.Data;
using Fitko.Data.Extensions;

namespace Fitko.API.Extensions;

public static class ActivityTypeResponseExtensions
{
    public static async Task<GetActivityTypesResponse> GetActivityTypesAsync(this FitkoDbContext dbContext)
    {
        var activityTypes = await dbContext.GetActiveActivityTypesAsync();

        return new GetActivityTypesResponse
        {
            Success = true,
            Status = ResponseStatus.Success,
            ActivityTypes = activityTypes.Select(activityType => new ActivityTypeItem
            {
                Code = activityType.Code,
                Name = activityType.Name,
                MetricType = activityType.MetricTypeCode,
                MetricTypeName = activityType.MetricTypeName
            }).ToList()
        };
    }
}
