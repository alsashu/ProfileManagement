using UMS.Application.DTOs;

namespace UMS.Application.Interfaces;

public interface IRoleService
{
    Task<IEnumerable<RoleDto>> GetAllAsync();
    Task<IEnumerable<RoleDto>> GetByApplicationIdAsync(int applicationId);
    Task<RoleDto> CreateAsync(CreateRoleDto dto);
}
