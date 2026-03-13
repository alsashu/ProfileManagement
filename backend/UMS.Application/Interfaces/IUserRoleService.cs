using UMS.Application.DTOs;

namespace UMS.Application.Interfaces;

public interface IUserRoleService
{
    Task<IEnumerable<UserRoleDto>> GetAllAsync();
    Task<IEnumerable<UserRoleDto>> GetByUserIdAsync(int userId);
    Task<UserRoleDto> AssignRoleAsync(CreateUserRoleDto dto);
}
