using Microsoft.EntityFrameworkCore;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;
using UMS.Infrastructure.Data;

namespace UMS.Infrastructure.Repositories;

public class UserProjectRepository : IUserProjectRepository
{
    private readonly ApplicationDbContext _context;

    public UserProjectRepository(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<UserProject>> GetByUserIdAsync(int userId) =>
        await _context.UserProjects.Where(up => up.UserId == userId).ToListAsync();

    public async Task<IEnumerable<int>> GetProjectIdsByUserIdAsync(int userId) =>
        await _context.UserProjects.Where(up => up.UserId == userId).Select(up => up.ProjectId).ToListAsync();

    public async Task AddAsync(UserProject userProject)
    {
        _context.UserProjects.Add(userProject);
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<UserProject> userProjects)
    {
        _context.UserProjects.AddRange(userProjects);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteByUserIdAsync(int userId)
    {
        var items = await _context.UserProjects.Where(up => up.UserId == userId).ToListAsync();
        _context.UserProjects.RemoveRange(items);
        await _context.SaveChangesAsync();
    }
}
