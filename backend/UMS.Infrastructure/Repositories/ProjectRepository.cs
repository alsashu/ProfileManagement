using Microsoft.EntityFrameworkCore;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;
using UMS.Infrastructure.Data;

namespace UMS.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _context;

    public ProjectRepository(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<Project>> GetAllAsync() =>
        await _context.Projects.Include(p => p.Application).ToListAsync();

    public async Task<IEnumerable<Project>> GetByApplicationIdAsync(int applicationId) =>
        await _context.Projects.Where(p => p.ApplicationId == applicationId).ToListAsync();

    public async Task<Project?> GetByIdAsync(int id) =>
        await _context.Projects.FindAsync(id);

    public async Task<Project> AddAsync(Project project)
    {
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task UpdateAsync(Project project)
    {
        _context.Projects.Update(project);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Project project)
    {
        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
    }
}
