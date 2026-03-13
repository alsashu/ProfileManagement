using Microsoft.EntityFrameworkCore;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;
using UMS.Infrastructure.Data;

namespace UMS.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly ApplicationDbContext _context;

    public RoleRepository(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<Role>> GetAllAsync() =>
        await _context.Roles.Include(r => r.Application).ToListAsync();

    public async Task<IEnumerable<Role>> GetByApplicationIdAsync(int applicationId) =>
        await _context.Roles.Where(r => r.ApplicationId == applicationId).ToListAsync();

    public async Task<Role?> GetByIdAsync(int id) =>
        await _context.Roles.FindAsync(id);

    public async Task<Role> AddAsync(Role role)
    {
        _context.Roles.Add(role);
        await _context.SaveChangesAsync();
        return role;
    }
}
