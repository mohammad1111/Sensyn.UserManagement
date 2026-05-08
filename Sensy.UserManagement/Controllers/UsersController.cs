
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sensy.UserManagement.DTOs;
using Sensy.UserManagement.Models;
using Sensy.UserManagement.Repositories;
using Sensy.UserManagement.Services;


namespace Sensy.UserManagement.Controllers;



[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly UserRepository _userRepository;
    private readonly AuthService _authService;

    public UsersController(UserRepository userRepository, AuthService authService)
    {
        _userRepository = userRepository;
        _authService = authService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        var existing = await _userRepository.GetByUsernameAsync(request.Username);
        if (existing is not null)
            return Conflict(new { message = "این نام کاربری قبلاً ثبت شده است." });

        var user = new AppUser
        {
            Username = request.Username,
            PasswordHash = _authService.HashPassword(request.Password),
            Role = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role!,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await _userRepository.CreateAsync(user);

        return Ok(new
        {
            message = "کاربر با موفقیت ساخته شد.",
            user = new
            {
                user.Id,
                user.Username,
                user.Role,
                user.CreatedAt,
                user.IsActive
            }
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userRepository.GetAllAsync();

        return Ok(users.Select(user => new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role,
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive
        }));
    }
}