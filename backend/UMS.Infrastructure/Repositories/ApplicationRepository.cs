using Microsoft.EntityFrameworkCore;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;
using UMS.Infrastructure.Data;

namespace UMS.Infrastructure.Repositories;

public class ApplicationRepository : IApplicationRepository
{
    private readonly ApplicationDbContext _context;

    public ApplicationRepository(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<UmbrellaApplication>> GetAllAsync() =>
        await _context.Applications.ToListAsync();

    public async Task<UmbrellaApplication?> GetByIdAsync(int id) =>
        await _context.Applications.FindAsync(id);

    public async Task<UmbrellaApplication?> GetByNameAsync(string name) =>
        await _context.Applications.FirstOrDefaultAsync(a => a.Name == name);

    public async Task<UmbrellaApplication> AddAsync(UmbrellaApplication application)
    {
        _context.Applications.Add(application);
        await _context.SaveChangesAsync();
        return application;
    }

    public async Task UpdateAsync(UmbrellaApplication application)
    {
        _context.Applications.Update(application);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(UmbrellaApplication application)
    {
        _context.Applications.Remove(application);
        await _context.SaveChangesAsync();
    }
}
