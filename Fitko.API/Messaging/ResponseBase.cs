namespace Fitko.API.Messaging;

public abstract class ResponseBase
{
    public bool Success { get; set; }
    public ResponseStatus Status { get; set; } = ResponseStatus.BadRequest;
    public string? Message { get; set; }
    public IReadOnlyList<string> Errors { get; set; } = [];
}
