using UMS.Application.DTOs;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;

namespace UMS.Application.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _repository;

    public RoleService(IRoleRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<RoleDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(r => new RoleDto(r.Id, r.ApplicationId, r.RoleName, r.Description));
    }

    public async Task<IEnumerable<RoleDto>> GetByApplicationIdAsync(int applicationId)
    {
        var items = await _repository.GetByApplicationIdAsync(applicationId);
        return items.Select(r => new RoleDto(r.Id, r.ApplicationId, r.RoleName, r.Description));
    }

    public async Task<RoleDto> CreateAsync(CreateRoleDto dto)
    {
        var entity = new Role
        {
            ApplicationId = dto.ApplicationId,
            RoleName = dto.RoleName,
            Description = dto.Description
        };
        var created = await _repository.AddAsync(entity);
        return new RoleDto(created.Id, created.ApplicationId, created.RoleName, created.Description);
    }
}
