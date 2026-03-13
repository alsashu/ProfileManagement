using UMS.Domain.Entities;

namespace UMS.Application.Interfaces;

public interface IUserRoleRepository
{
    Task<IEnumerable<UserRole>> GetByUserIdAsync(int userId);
    Task<IEnumerable<UserRole>> GetByUserIdWithDetailsAsync(int userId, int? applicationId = null);
    Task<IEnumerable<UserRole>> GetAllAsync();
    Task AddAsync(UserRole userRole);
    Task DeleteAsync(UserRole userRole);
    Task DeleteByUserAndProjectAndRoleAsync(int userId, int projectId, int roleId);
}
