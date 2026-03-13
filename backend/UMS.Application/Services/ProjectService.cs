using UMS.Application.DTOs;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;

namespace UMS.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _repository;

    public ProjectService(IProjectRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProjectDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(p => new ProjectDto(p.Id, p.ApplicationId, p.ProjectCode, p.ProjectName, p.Description));
    }

    public async Task<IEnumerable<ProjectDto>> GetByApplicationIdAsync(int applicationId)
    {
        var items = await _repository.GetByApplicationIdAsync(applicationId);
        return items.Select(p => new ProjectDto(p.Id, p.ApplicationId, p.ProjectCode, p.ProjectName, p.Description));
    }

    public async Task<ProjectDto?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item == null ? null : new ProjectDto(item.Id, item.ApplicationId, item.ProjectCode, item.ProjectName, item.Description);
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectDto dto)
    {
        var entity = new Project
        {
            ApplicationId = dto.ApplicationId,
            ProjectCode = Guid.NewGuid().ToString(),
            ProjectName = dto.ProjectName,
            Description = dto.Description
        };
        var created = await _repository.AddAsync(entity);
        return new ProjectDto(created.Id, created.ApplicationId, created.ProjectCode, created.ProjectName, created.Description);
    }

    public async Task<ProjectDto?> UpdateAsync(int id, UpdateProjectDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return null;

        entity.ApplicationId = dto.ApplicationId;
        entity.ProjectName = dto.ProjectName;
        entity.Description = dto.Description;
        await _repository.UpdateAsync(entity);
        return new ProjectDto(entity.Id, entity.ApplicationId, entity.ProjectCode, entity.ProjectName, entity.Description);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return false;
        await _repository.DeleteAsync(entity);
        return true;
    }
}
