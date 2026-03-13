using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UMS.Application.DTOs;
using UMS.Application.Interfaces;

namespace UMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "UMSAccess")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _service;

    public RolesController(IRoleService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoleDto>>> Get([FromQuery] int? applicationId)
    {
        if (applicationId.HasValue)
            return Ok(await _service.GetByApplicationIdAsync(applicationId.Value));
        return Ok(await _service.GetAllAsync());
    }

    [HttpPost]
    public async Task<ActionResult<RoleDto>> Post([FromBody] CreateRoleDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }
}
