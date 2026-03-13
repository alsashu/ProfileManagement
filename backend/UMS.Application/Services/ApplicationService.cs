using UMS.Application.DTOs;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;

namespace UMS.Application.Services;

public class ApplicationService : IApplicationService
{
    private readonly IApplicationRepository _repository;

    public ApplicationService(IApplicationRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ApplicationDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(a => new ApplicationDto(a.Id, a.Name, a.Description, a.CreatedAt));
    }

    public async Task<ApplicationDto?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item == null ? null : new ApplicationDto(item.Id, item.Name, item.Description, item.CreatedAt);
    }

    public async Task<ApplicationDto> CreateAsync(CreateApplicationDto dto)
    {
        var entity = new UmbrellaApplication
        {
            Name = dto.Name,
            Description = dto.Description
        };
        var created = await _repository.AddAsync(entity);
        return new ApplicationDto(created.Id, created.Name, created.Description, created.CreatedAt);
    }

    public async Task<ApplicationDto?> UpdateAsync(int id, UpdateApplicationDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return null;

        entity.Name = dto.Name;
        entity.Description = dto.Description;
        await _repository.UpdateAsync(entity);
        return new ApplicationDto(entity.Id, entity.Name, entity.Description, entity.CreatedAt);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return false;
        await _repository.DeleteAsync(entity);
        return true;
    }
}
