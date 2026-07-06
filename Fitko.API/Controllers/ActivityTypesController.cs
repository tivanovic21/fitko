using Fitko.API.DTOs.ActivityTypes;
using Fitko.API.Extensions;
using Fitko.Data;
using Microsoft.AspNetCore.Mvc;

namespace Fitko.API.Controllers;

[ApiController]
[Route("api/activity-types")]
public class ActivityTypesController(FitkoDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var response = await dbContext.GetActivityTypesAsync();
        var activityTypes = response.ActivityTypes.Select(activityType => new ActivityTypeDto
        {
            Code = activityType.Code,
            Name = activityType.Name,
            MetricType = activityType.MetricType,
            MetricTypeName = activityType.MetricTypeName
        });

        return Ok(activityTypes);
    }
}
