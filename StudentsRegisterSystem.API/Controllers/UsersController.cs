using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentsRegisterSystem.Business.DTOs;
using StudentsRegisterSystem.Business.Services.Abstarctions;

namespace StudentsRegisterSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var user = await authService.RegisterAsync(dto);
        if (user == null) return BadRequest("User already exists");

        return Ok(user);
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var token = await authService.LoginAsync(dto);
        if (token == null) return BadRequest("Invalid credentials");

        return Ok(token);
    }

    [Authorize]

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        
        return Ok();
    }


    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] string token)
    {
        var newToken = await authService.RefreshTokenAsync(token);
        if (newToken == null) return BadRequest("Invalid or expired refresh token");

        return Ok(newToken);
    }
}