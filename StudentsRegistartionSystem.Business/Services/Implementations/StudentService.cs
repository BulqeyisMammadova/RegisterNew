using Microsoft.EntityFrameworkCore;
using StudentsRegisterSystem.Business.DTOs;
using StudentsRegisterSystem.Business.Extensions;
using StudentsRegisterSystem.Business.Services.Abstarctions;
using StudentsRegisterSystem.Core.Entities;
using StudentsRegisterSystem.DataAccess.Repositories.Abstarctions;

namespace StudentsRegisterSystem.Business.Services.Implementations;

public class StudentService(IUnitOfWork unitOfWork) : IStudentService
{
    public async Task<StudentDto?> CreateAsync(StudentCreateDto dto)
    {
        var university = await unitOfWork.Universities.GetByIdAsync(dto.UniversityId);
        if (university == null) return null;
        var student = new Student
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            UniversityId = dto.UniversityId
        };
        await unitOfWork.Students.AddAsync(student);
        await unitOfWork.SaveChangesAsync();

        return new StudentDto
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            Email = student.Email,
            UniversityId = student.UniversityId
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await unitOfWork.Students.GetByIdAsync(id);
        if (student == null) return false;
        var teacherStudents = await unitOfWork.TeacherStudents.Query()
            .Where(ts => ts.StudentId == id)
            .ToListAsync();
        foreach (var ts in teacherStudents)
        {
            unitOfWork.TeacherStudents.Delete(ts);
        }
        unitOfWork.Students.Delete(student);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<List<StudentDto>> GetAllAsync(PaginationParams p)
    {
        var allStudents = await unitOfWork.Students.Query()
        .OrderBy(s => s.Id)
        .Select(s => new StudentDto
        {
            Id = s.Id,
            FirstName = s.FirstName,
            LastName = s.LastName,
            Email = s.Email,
            UniversityId = s.UniversityId
        })
        .ToPagedAsync(p);
        return allStudents;
    }
    



    public async Task<StudentDto?> GetByIdAsync(int id)
    {
        var student = await unitOfWork.Students.GetByIdAsync(id);
        if (student == null) return null;
        return new StudentDto
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            Email = student.Email,
            UniversityId = student.UniversityId
        };
    }

    public async Task<bool> UpdateAsync(int id, StudentCreateDto dto)
    {
        var student = await unitOfWork.Students.GetByIdAsync(id);
        if (student == null) return false;
        var university = await unitOfWork.Universities.GetByIdAsync(dto.UniversityId);
        if (university == null) return false;

        student.FirstName = dto.FirstName;
        student.LastName = dto.LastName;
        student.Email = dto.Email;
        student.UniversityId = dto.UniversityId;


        unitOfWork.Students.Update(student);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<List<TeacherDto>> GetTeachersAsync(int studentId)
    {
        var teachers = await unitOfWork.TeacherStudents.Query().
            Include(x => x.Teacher).
            ThenInclude(x => x.Phones).
            Where(x => x.StudentId == studentId).
            ToListAsync();
        return teachers.Select(t => new TeacherDto
        {
            Id = t.Teacher.Id,
            FirstName = t.Teacher.FirstName,
            LastName = t.Teacher.LastName,
            Email = t.Teacher.Email,
            UniversityId = t.Teacher.UniversityId,
            Phones = t.Teacher.Phones.Select(phone => new PhoneDto
            {
                Id = phone.Id,
                Number = phone.Number
            }).ToList()
        }).ToList();
    }

}
