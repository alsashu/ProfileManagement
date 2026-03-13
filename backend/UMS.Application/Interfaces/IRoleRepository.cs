using UMS.Domain.Entities;

namespace UMS.Application.Interfaces;

public interface IRoleRepository
{
    Task<IEnumerable<Role>> GetAllAsync();
    Task<IEnumerable<Role>> GetByApplicationIdAsync(int applicationId);
    Task<Role?> GetByIdAsync(int id);
    Task<Role> AddAsync(Role role);
}
