using UMS.Domain.Entities;

namespace UMS.Application.Interfaces;

public interface IUserProjectRepository
{
    Task<IEnumerable<UserProject>> GetByUserIdAsync(int userId);
    Task<IEnumerable<int>> GetProjectIdsByUserIdAsync(int userId);
    Task AddAsync(UserProject userProject);
    Task AddRangeAsync(IEnumerable<UserProject> userProjects);
    Task DeleteByUserIdAsync(int userId);
}
