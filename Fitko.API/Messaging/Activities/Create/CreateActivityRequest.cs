namespace Fitko.API.Messaging.Activities.Create;

public class CreateActivityRequest
{
    public string UserId { get; init; } = string.Empty;
    public string DateTime { get; init; } = string.Empty;
    public string? Sport { get; init; }
    public int? Steps { get; init; }
    public decimal? Distance { get; init; }
    public string? Duration { get; init; }
}
