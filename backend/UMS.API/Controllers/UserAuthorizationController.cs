using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using UMS.Application.DTOs;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;
using UMS.Infrastructure.Data;

namespace UMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserAuthorizationController : ControllerBase
{
    private const string AppIdHeader = "app_id";
    private const string EmailIdHeader = "email_id";

    private readonly IUserAuthorizationService _service;
    private readonly ApplicationDbContext _context;

    public UserAuthorizationController(IUserAuthorizationService service, ApplicationDbContext context)
    {
        _service = service;
        _context = context;
    }

    /// <summary>
    /// Returns authenticated user details with project-wise roles and JWT authorization token.
    /// Requires app_id and email_id in request headers.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<UserAuthorizationResponse>> GetUserAuthorization(
        [FromHeader(Name = AppIdHeader)] string? appId,
        [FromHeader(Name = EmailIdHeader)] string? emailId)
    {
        if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(emailId))
        {
            Log.Warning("UserAuthorization: Missing app_id or email_id headers");
            return BadRequest(new { error = "Request must include app_id and email_id headers." });
        }

        var result = await _service.GetUserAuthorizationAsync(appId, emailId);

        if (result == null)
        {
            Log.Warning("UserAuthorization: Validation failed for app_id={AppId}, email_id={EmailId}", appId, emailId);
            await LogAuditAsync(null, emailId, success: false);
            return Unauthorized(new { error = "Invalid app_id or email_id. Application or user not found." });
        }

        await LogAuditAsync(result.Username, result.Email, success: true);
        Log.Information("UserAuthorization: Success for user {Username}", result.Username);

        return Ok(result);
    }

    private async Task LogAuditAsync(string? username, string email, bool success)
    {
        _context.AuditLogs.Add(new AuditLog
        {
            Username = username ?? email,
            Action = "UserAuthorization",
            Details = success ? "User authorization retrieved" : "User authorization failed",
            EntityType = "UserAuthorization",
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
    }
}
