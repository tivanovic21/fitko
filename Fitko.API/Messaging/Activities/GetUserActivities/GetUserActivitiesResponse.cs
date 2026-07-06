namespace Fitko.API.Messaging.Activities.GetUserActivities;

public class GetUserActivitiesResponse : ResponseBase
{
    public IReadOnlyList<UserActivityItem> Activities { get; set; } = [];
}
