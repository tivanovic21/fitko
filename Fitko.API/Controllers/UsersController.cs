using Fitko.API.DTOs.Activities;
using Fitko.API.DTOs.Users;
using Fitko.API.Extensions;
using Fitko.API.Messaging;
using Fitko.Data;
using Microsoft.AspNetCore.Mvc;

namespace Fitko.API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(FitkoDbContext dbContext) : ControllerBase
{
    [HttpGet("{userId}/activities")]
    public async Task<IActionResult> GetActivities(string userId)
    {
        var response = await userId.GetUserActivitiesAsync(dbContext);
        if (!response.Success)
        {
            return ToErrorResult(response);
        }

        var activities = response.Activities.Select(activity => new ActivityDto
        {
            ActivityId = activity.ActivityId,
            DateTime = activity.DateTime,
            Sport = activity.Sport,
            SportName = activity.SportName,
            MetricType = activity.MetricType,
            MetricValue = activity.MetricValue,
            Points = activity.Points
        });

        return Ok(activities);
    }

    [HttpGet("{userId}/dashboard")]
    public async Task<IActionResult> GetDashboard(string userId)
    {
        var response = await userId.GetUserDashboardAsync(dbContext);
        if (!response.Success)
        {
            return ToErrorResult(response);
        }

        return Ok(new UserDashboardDto
        {
            UserId = response.UserId,
            FirstName = response.FirstName,
            LastName = response.LastName,
            TotalPoints = response.TotalPoints,
            Activities = response.Activities.Select(activity => new ActivityDto
            {
                ActivityId = activity.ActivityId,
                DateTime = activity.DateTime,
                Sport = activity.Sport,
                SportName = activity.SportName,
                MetricType = activity.MetricType,
                MetricValue = activity.MetricValue,
                Points = activity.Points
            }).ToList(),
            Breakdown = response.Breakdown.Select(item => new DashboardActivityBreakdownDto
            {
                Sport = item.Sport,
                SportName = item.SportName,
                ActivityCount = item.ActivityCount,
                TotalMetricValue = item.TotalMetricValue,
                TotalPoints = item.TotalPoints
            }).ToList()
        });
    }

    private IActionResult ToErrorResult(ResponseBase response)
    {
        if (response.Status == ResponseStatus.NotFound)
        {
            return NotFound(new { response.Message, response.Errors });
        }

        return BadRequest(new { response.Message, response.Errors });
    }
}
