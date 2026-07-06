using Fitko.API.DTOs.Activities;
using Fitko.API.Extensions;
using Fitko.API.Messaging;
using Fitko.API.Messaging.Activities.Create;
using Fitko.Data;
using Microsoft.AspNetCore.Mvc;

namespace Fitko.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivitiesController(FitkoDbContext dbContext) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateActivityDto dto)
    {
        var response = await new CreateActivityRequest
        {
            UserId = dto.UserId,
            DateTime = dto.DateTime,
            Sport = dto.Sport,
            Steps = dto.Steps,
            Distance = dto.Distance,
            Duration = dto.Duration
        }.CreateActivityAsync(dbContext);

        if (!response.Success)
        {
            if (response.Status == ResponseStatus.NotFound)
            {
                return NotFound(new { response.Message, response.Errors });
            }

            return BadRequest(new { response.Message, response.Errors });
        }

        return Ok(new CreateActivityResponseDto { ActivityId = response.ActivityId });
    }
}
