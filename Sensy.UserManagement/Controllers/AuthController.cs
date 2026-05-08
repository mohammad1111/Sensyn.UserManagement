
using Microsoft.AspNetCore.Mvc;
using Sensy.UserManagement.DTOs;
using Sensy.UserManagement.Repositories;
using Sensy.UserManagement.Services;


namespace Sensy.UserManagement.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserRepository _userRepository;
    private readonly AuthService _authService;
    private readonly TokenService _tokenService;

    public AuthController(UserRepository userRepository, AuthService authService, TokenService tokenService)
    {
        _userRepository = userRepository;
        _authService = authService;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);

        if (user is null || !user.IsActive)
            return Unauthorized(new { message = "نام کاربری یا رمز عبور اشتباه است." });

        if (!_authService.VerifyPassword(request.Password, user.PasswordHash))
            return Unauthorized(new { message = "نام کاربری یا رمز عبور اشتباه است." });

        var token = _tokenService.CreateToken(user);

        return Ok(new
        {
            accessToken = token,
            tokenType = "Bearer",
            expiresInMinutes = 1440,
            user = new
            {
                user.Id,
                user.Username,
                user.Role
            }
        });
    }
}
