using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UMS.Application.DTOs;
using UMS.Application.Interfaces;

namespace UMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "UMSAccess")]
public class UserRolesController : ControllerBase
{
    private readonly IUserRoleService _service;

    public UserRolesController(IUserRoleService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserRoleDto>>> Get([FromQuery] int? userId)
    {
        if (userId.HasValue)
            return Ok(await _service.GetByUserIdAsync(userId.Value));
        return Ok(await _service.GetAllAsync());
    }

    [HttpPost]
    public async Task<ActionResult<UserRoleDto>> Post([FromBody] CreateUserRoleDto dto)
    {
        var created = await _service.AssignRoleAsync(dto);
        return Ok(created);
    }
}
