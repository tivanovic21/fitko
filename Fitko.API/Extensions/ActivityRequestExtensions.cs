using System.Globalization;
using Fitko.API.Messaging;
using Fitko.API.Messaging.Activities.Create;
using Fitko.API.Messaging.Activities.GetUserActivities;
using Fitko.Data;
using Fitko.Data.Extensions;
using Fitko.Data.Models;

namespace Fitko.API.Extensions;

public static class ActivityRequestExtensions
{
    public static async Task<CreateActivityResponse> CreateActivityAsync(
        this CreateActivityRequest request,
        FitkoDbContext dbContext)
    {
        var validationErrors = Validate(request, out var normalizedRequest);
        if (validationErrors.Count > 0)
        {
            return new CreateActivityResponse
            {
                Message = "Activity request is invalid.",
                Errors = validationErrors
            };
        }

        var user = await dbContext.FindUserByUidAsync(request.UserId);
        if (user is null)
        {
            return new CreateActivityResponse
            {
                Status = ResponseStatus.NotFound,
                Message = "User was not found."
            };
        }

        var activityType = await dbContext.FindActivityTypeByCodeAsync(normalizedRequest.ActivityTypeCode);
        if (activityType is null)
        {
            return new CreateActivityResponse
            {
                Message = "Activity type was not found."
            };
        }

        var points = activityType.Code.CalculatePoints(normalizedRequest.MetricValue);
        var activity = await dbContext.CreateActivityAsync(
            user.Id,
            activityType.Id,
            normalizedRequest.OccurredAtUtc,
            normalizedRequest.MetricValue,
            points);

        return new CreateActivityResponse
        {
            Success = true,
            Status = ResponseStatus.Success,
            ActivityId = activity.Id
        };
    }

    public static async Task<GetUserActivitiesResponse> GetUserActivitiesAsync(
        this string userId,
        FitkoDbContext dbContext)
    {
        var user = await dbContext.FindUserByUidAsync(userId);
        if (user is null)
        {
            return new GetUserActivitiesResponse
            {
                Status = ResponseStatus.NotFound,
                Message = "User was not found."
            };
        }

        var activities = await dbContext.GetUserActivityHistoryAsync(user.Id);

        return new GetUserActivitiesResponse
        {
            Success = true,
            Status = ResponseStatus.Success,
            Activities = activities.Select(ToUserActivityItem).ToList()
        };
    }

    public static UserActivityItem ToUserActivityItem(this ActivityHistoryItem activity)
    {
        return new UserActivityItem
        {
            ActivityId = activity.ActivityId,
            DateTime = activity.OccurredAtUtc.ToString("O", CultureInfo.InvariantCulture),
            Sport = string.IsNullOrWhiteSpace(activity.ActivityTypeCode)
                ? "unknown"
                : activity.ActivityTypeCode,
            SportName = string.IsNullOrWhiteSpace(activity.ActivityTypeName)
                ? "Unknown activity"
                : activity.ActivityTypeName,
            MetricType = string.IsNullOrWhiteSpace(activity.MetricTypeCode)
                ? "unknown"
                : activity.MetricTypeCode,
            MetricValue = activity.MetricValue,
            Points = activity.Points
        };
    }

    private static IReadOnlyList<string> Validate(
        CreateActivityRequest request,
        out NormalizedCreateActivityRequest normalizedRequest)
    {
        normalizedRequest = new NormalizedCreateActivityRequest();
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.UserId))
        {
            errors.Add("User id is required.");
        }

        var occurredAtUtc = DateTimeOffset.MinValue;
        if (string.IsNullOrWhiteSpace(request.DateTime))
        {
            errors.Add("DateTime is required.");
        }
        else if (!DateTimeOffset.TryParse(
            request.DateTime,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out occurredAtUtc))
        {
            errors.Add("DateTime must be a valid ISO 8601 value.");
        }

        var hasSport = !string.IsNullOrWhiteSpace(request.Sport);
        var activityTypeCode = hasSport
            ? request.Sport!.Trim().ToLowerInvariant()
            : "daily_steps";

        decimal metricValue = 0;
        if (!hasSport)
        {
            ValidateDailyStepsActivity(request, errors, out metricValue);
        }
        else
        {
            switch (activityTypeCode)
            {
                case "running":
                case "walking":
                case "cycling":
                    ValidateDistanceActivity(request, errors, out metricValue);
                    break;
                case "gym":
                case "swimming":
                    ValidateDurationActivity(request, errors, out metricValue);
                    break;
                default:
                    errors.Add("Sport is not supported.");
                    break;
            }
        }

        if (errors.Count == 0)
        {
            normalizedRequest = new NormalizedCreateActivityRequest
            {
                ActivityTypeCode = activityTypeCode,
                OccurredAtUtc = occurredAtUtc.ToUniversalTime(),
                MetricValue = metricValue
            };
        }

        return errors;
    }

    private static void ValidateDistanceActivity(
        CreateActivityRequest request,
        List<string> errors,
        out decimal metricValue)
    {
        metricValue = request.Distance.GetValueOrDefault();

        if (request.Distance is null or <= 0)
        {
            errors.Add("Running, walking and cycling require a positive distance.");
        }

        if (request.Duration is not null || request.Steps is not null)
        {
            errors.Add("Running, walking and cycling cannot include duration or steps.");
        }
    }

    private static void ValidateDurationActivity(
        CreateActivityRequest request,
        List<string> errors,
        out decimal metricValue)
    {
        metricValue = 0;

        if (string.IsNullOrWhiteSpace(request.Duration))
        {
            errors.Add("Gym and swimming require duration.");
        }
        else if (TryParseDurationSeconds(request.Duration, out var durationSeconds))
        {
            metricValue = durationSeconds;
        }
        else
        {
            errors.Add("Duration must use minutes:seconds format.");
        }

        if (request.Distance is not null || request.Steps is not null)
        {
            errors.Add("Gym and swimming cannot include distance or steps.");
        }
    }

    private static void ValidateDailyStepsActivity(
        CreateActivityRequest request,
        List<string> errors,
        out decimal metricValue)
    {
        metricValue = request.Steps.GetValueOrDefault();

        if (request.Steps is null or <= 0)
        {
            errors.Add("Daily steps require a positive steps value.");
        }

        if (request.Distance is not null || request.Duration is not null)
        {
            errors.Add("Daily steps cannot include distance or duration.");
        }
    }

    private static bool TryParseDurationSeconds(string duration, out int seconds)
    {
        seconds = 0;
        var parts = duration.Split(':', StringSplitOptions.TrimEntries);
        if (parts.Length != 2)
        {
            return false;
        }

        if (!int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var minutes) ||
            !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var remainingSeconds))
        {
            return false;
        }

        if (minutes < 0 || remainingSeconds is < 0 or > 59)
        {
            return false;
        }

        seconds = (minutes * 60) + remainingSeconds;
        return seconds > 0;
    }

    private sealed class NormalizedCreateActivityRequest
    {
        public string ActivityTypeCode { get; init; } = string.Empty;
        public DateTimeOffset OccurredAtUtc { get; init; }
        public decimal MetricValue { get; init; }
    }
}
