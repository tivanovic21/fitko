using Fitko.API.DTOs.Auth;
using Fitko.API.Extensions;
using Fitko.API.Messaging;
using Fitko.API.Messaging.Auth.Login;
using Fitko.API.Messaging.Auth.Register;
using Fitko.Data;
using Microsoft.AspNetCore.Mvc;

namespace Fitko.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(FitkoDbContext dbContext) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var request = new RegisterRequest()
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName
        };

        var response = await request.RegisterUserAsync(dbContext);

        if (response.Success)
            return Ok(new RegisterResponseDto { UserId = response.UserId });

        if (response.Status == ResponseStatus.Conflict)
        {
            return Conflict(new { response.Message, response.Errors });
        }

        return BadRequest(new { response.Message, response.Errors });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var request = new LoginRequest
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName
        };

        var response = await request.LoginUserAsync(dbContext);

        if (response.Success)
        {
            return Ok(new LoginResponseDto { UserId = response.UserId });
        }

        if (response.Status == ResponseStatus.NotFound)
        {
            return NotFound(new { response.Message, response.Errors });
        }

        return BadRequest(new { response.Message, response.Errors });
    }
}
