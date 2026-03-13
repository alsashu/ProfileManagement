using UMS.Domain.Entities;

namespace UMS.Application.Interfaces;

public interface IApplicationRepository
{
    Task<IEnumerable<UmbrellaApplication>> GetAllAsync();
    Task<UmbrellaApplication?> GetByIdAsync(int id);
    Task<UmbrellaApplication?> GetByNameAsync(string name);
    Task<UmbrellaApplication> AddAsync(UmbrellaApplication application);
    Task UpdateAsync(UmbrellaApplication application);
    Task DeleteAsync(UmbrellaApplication application);
}
