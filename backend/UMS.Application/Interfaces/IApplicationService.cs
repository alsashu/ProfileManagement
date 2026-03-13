using UMS.Application.DTOs;

namespace UMS.Application.Interfaces;

public interface IApplicationService
{
    Task<IEnumerable<ApplicationDto>> GetAllAsync();
    Task<ApplicationDto?> GetByIdAsync(int id);
    Task<ApplicationDto> CreateAsync(CreateApplicationDto dto);
    Task<ApplicationDto?> UpdateAsync(int id, UpdateApplicationDto dto);
    Task<bool> DeleteAsync(int id);
}
