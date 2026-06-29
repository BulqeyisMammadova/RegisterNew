using StudentsRegisterSystem.Business.DTOs;

namespace StudentsRegisterSystem.Business.Services.Abstarctions;

public interface ISubjectService
{
    Task<List<SubjectDto>> GetAllAsync(PaginationParams p);
    Task<SubjectDto?> GetByIdAsync(int id);
    Task<SubjectDto> CreateAsync(SubjectCreateDto dto);
    Task<bool> UpdateAsync(int id, SubjectCreateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<List<TeacherDto>> GetTeachersAsync(int subjectId);
}

