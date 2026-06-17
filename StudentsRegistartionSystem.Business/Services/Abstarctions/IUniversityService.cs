using StudentsRegisterSystem.Business.DTOs;

namespace StudentsRegisterSystem.Business.Services.Abstarctions;

public interface IUniversityService
{
    Task<List<UniversityDto>> GetAllAsync();
    Task<UniversityDto?> GetByIdAsync(int id);
    Task<UniversityDto> CreateAsync(UniversityCreateDto dto);
    Task<bool> UpdateAsync(int id, UniversityCreateDto dto);
    Task<bool> DeleteAsync(int id);
}

