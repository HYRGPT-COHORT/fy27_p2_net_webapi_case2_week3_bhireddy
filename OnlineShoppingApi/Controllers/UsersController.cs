using Microsoft.AspNetCore.Mvc;
using OnlineShoppingApi.DTOs;
using OnlineShoppingApi.Services;

namespace OnlineShoppingApi.Controllers;

[ApiController]
[Route("api/User")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        try
        {
            var result = await _userService.RegisterAsync(request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromQuery] LoginRequestDto request)
    {
        var isValidUser = await _userService.LoginAsync(request);

        if (!isValidUser)
            return Unauthorized("Username or password is wrong.");

        return Ok("User Logged in successfully");
    }
}