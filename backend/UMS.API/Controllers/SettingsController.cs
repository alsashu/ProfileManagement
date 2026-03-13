using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Domain.Entities;
using UMS.Infrastructure.Data;

namespace UMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "UMSAccess")]
public class SettingsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SettingsController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var settings = await _context.SystemSettings.ToListAsync();
        var grouped = settings.GroupBy(s => s.Category).ToDictionary(g => g.Key, g => g.ToDictionary(x => x.Key, x => x.Value));
        return Ok(grouped);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] Dictionary<string, Dictionary<string, string>> settings)
    {
        foreach (var (category, kv) in settings)
        {
            foreach (var (key, value) in kv)
            {
                var existing = await _context.SystemSettings.FirstOrDefaultAsync(s => s.Category == category && s.Key == key);
                if (existing != null)
                {
                    existing.Value = value;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    _context.SystemSettings.Add(new SystemSetting { Category = category, Key = key, Value = value });
                }
            }
        }
        await _context.SaveChangesAsync();
        return Ok();
    }
}
