using Fitko.API.Messaging;

namespace Fitko.API.Messaging.Auth.Register;

public class RegisterResponse : ResponseBase
{
    public string UserId { get; set; } = string.Empty;
}
