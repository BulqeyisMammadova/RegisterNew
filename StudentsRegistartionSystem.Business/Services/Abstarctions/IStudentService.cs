using StudentsRegisterSystem.Business.DTOs;

namespace StudentsRegisterSystem.Business.Services.Abstarctions;

public interface IStudentService
{
    Task<List<StudentDto>> GetAllAsync(PaginationParams p);
    Task<StudentDto?> GetByIdAsync(int id);
    Task<StudentDto?> CreateAsync(StudentCreateDto dto);
    Task<bool> UpdateAsync(int id, StudentCreateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<List<TeacherDto>> GetTeachersAsync(int studentId);
}

