namespace Fitko.API.Messaging.ActivityTypes;

public class GetActivityTypesResponse : ResponseBase
{
    public IReadOnlyList<ActivityTypeItem> ActivityTypes { get; set; } = [];
}
