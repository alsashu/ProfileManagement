using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UMS.Application.DTOs;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;
using UMS.Infrastructure.Data;

namespace UMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ApplicationDbContext _context;

    public AuthController(IAuthService authService, ApplicationDbContext context)
    {
        _authService = authService;
        _context = context;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        if (result == null)
            return Unauthorized(new { error = "Invalid username or password" });
        if (result.User.UserType != "Admin" && result.User.UserType != "SuperAdmin")
            return StatusCode(403, new { error = "Access denied. UMS is restricted to Admin and Super Admin users." });
        _context.AuditLogs.Add(new AuditLog { Username = result.User.Username, Action = "Login", Details = "User logged in", CreatedAt = DateTime.UtcNow });
        await _context.SaveChangesAsync();
        return Ok(result);
    }

    [HttpPost("register")]
    [Authorize(Policy = "SuperAdminOnly")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var user = await _authService.RegisterAsync(request);
        return Ok(new UserInfoDto(user.Id, user.Username, user.Email, user.UserType));
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var success = await _authService.ForgotPasswordAsync(request.Email);
        return Ok(new { success, message = success ? "Reset email sent" : "Email not found" });
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var success = await _authService.ResetPasswordAsync(request.Token, request.NewPassword);
        if (!success) return BadRequest(new { error = "Invalid or expired token" });
        return Ok(new { success = true });
    }
}
