using Fitko.API.Messaging;
using Fitko.API.Messaging.Auth.Login;
using Fitko.API.Messaging.Auth.Register;
using Fitko.Data;
using Fitko.Data.Extensions;

namespace Fitko.API.Extensions;

public static class AuthRequestExtensions
{
    public static async Task<RegisterResponse> RegisterUserAsync(
        this RegisterRequest request,
        FitkoDbContext dbContext)
    {
        var firstName = request.FirstName.Trim();
        var lastName = request.LastName.Trim();

        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName))
        {
            return new RegisterResponse
            {
                Message = "First name and last name are required.",
                Errors = ["First name and last name cannot be empty."]
            };
        }

        var duplicateExists = await dbContext.UserNameExistsAsync(firstName, lastName);
        if (duplicateExists)
        {
            return new RegisterResponse
            {
                Status = ResponseStatus.Conflict,
                Message = "A user with the same first and last name already exists."
            };
        }

        var user = await dbContext.CreateUserAsync(firstName, lastName);

        return new RegisterResponse
        {
            Success = true,
            Status = ResponseStatus.Success,
            UserId = user.Uid
        };
    }

    public static async Task<LoginResponse> LoginUserAsync(
        this LoginRequest request,
        FitkoDbContext dbContext)
    {
        var firstName = request.FirstName.Trim();
        var lastName = request.LastName.Trim();

        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName))
        {
            return new LoginResponse
            {
                Message = "First name and last name are required.",
                Errors = ["First name and last name cannot be empty."]
            };
        }

        var user = await dbContext.FindUserByNameAsync(firstName, lastName);
        if (user is null)
        {
            return new LoginResponse
            {
                Status = ResponseStatus.NotFound,
                Message = "User was not found."
            };
        }

        return new LoginResponse
        {
            Success = true,
            Status = ResponseStatus.Success,
            UserId = user.Uid
        };
    }
}
