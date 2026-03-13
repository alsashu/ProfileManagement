using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Infrastructure.Data;

namespace UMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "UMSAccess")]
public class DashboardController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context) => _context = context;

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var users = await _context.Users.CountAsync();
        var applications = await _context.Applications.CountAsync();
        var projects = await _context.Projects.CountAsync();
        return Ok(new { users, applications, projects });
    }

    [HttpGet("recent-activities")]
    public async Task<IActionResult> GetRecentActivities()
    {
        var recentUsers = await _context.Users
            .OrderByDescending(u => u.CreatedAt)
            .Take(5)
            .Select(u => new { u.Username, u.Email, u.CreatedAt })
            .ToListAsync();
        return Ok(recentUsers);
    }
}
