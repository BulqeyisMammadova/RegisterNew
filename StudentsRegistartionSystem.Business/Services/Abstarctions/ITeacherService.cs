using StudentsRegisterSystem.Business.DTOs;

namespace StudentsRegisterSystem.Business.Services.Abstarctions;

public interface ITeacherService
{
    Task<List<TeacherDto>> GetAllAsync(PaginationParams p);
    Task<TeacherDto?> GetByIdAsync(int id);
    Task<TeacherDto?> CreateAsync(TeacherCreateDto dto);
    Task<bool> UpdateAsync(int id, TeacherCreateDto dto);
    Task<bool> DeleteAsync(int id);

    Task<bool> AddPhoneAsync(int teacherId, string number);

    Task<bool> AssignSubjectAsync(int teacherId, int subjectId);
    Task<List<SubjectDto>> GetSubjectsAsync(int teacherId,PaginationParams p);

    Task<bool> AssignStudentAsync(int teacherId, int studentId);
    Task<List<StudentDto>> GetStudentsAsync(int teacherId,PaginationParams p);
}

