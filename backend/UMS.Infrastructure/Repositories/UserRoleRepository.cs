using Microsoft.EntityFrameworkCore;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;
using UMS.Infrastructure.Data;

namespace UMS.Infrastructure.Repositories;

public class UserRoleRepository : IUserRoleRepository
{
    private readonly ApplicationDbContext _context;

    public UserRoleRepository(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<UserRole>> GetByUserIdAsync(int userId) =>
        await _context.UserRoles.Where(ur => ur.UserId == userId).ToListAsync();

    public async Task<IEnumerable<UserRole>> GetByUserIdWithDetailsAsync(int userId, int? applicationId = null)
    {
        var query = _context.UserRoles
            .Include(ur => ur.Project)
            .Include(ur => ur.Role)
            .Where(ur => ur.UserId == userId);
        if (applicationId.HasValue)
            query = query.Where(ur => ur.ApplicationId == applicationId.Value);
        return await query.ToListAsync();
    }

    public async Task<IEnumerable<UserRole>> GetAllAsync() =>
        await _context.UserRoles.ToListAsync();

    public async Task AddAsync(UserRole userRole)
    {
        _context.UserRoles.Add(userRole);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(UserRole userRole)
    {
        _context.UserRoles.Remove(userRole);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteByUserAndProjectAndRoleAsync(int userId, int projectId, int roleId)
    {
        var item = await _context.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.ProjectId == projectId && ur.RoleId == roleId);
        if (item != null)
        {
            _context.UserRoles.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
}
