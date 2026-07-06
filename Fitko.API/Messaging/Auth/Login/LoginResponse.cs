using Fitko.API.Messaging;

namespace Fitko.API.Messaging.Auth.Login;

public class LoginResponse : ResponseBase
{
    public string UserId { get; set; } = string.Empty;
}
