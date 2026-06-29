using Microsoft.EntityFrameworkCore;
using StudentsRegisterSystem.Business.DTOs;
using StudentsRegisterSystem.Business.Extensions;
using StudentsRegisterSystem.Business.Services.Abstarctions;
using StudentsRegisterSystem.Core.Entities;
using StudentsRegisterSystem.DataAccess.Repositories.Abstarctions;

namespace StudentsRegisterSystem.Business.Services.Implementations;

public class TeacherService(IUnitOfWork unitOfWork) : ITeacherService
{
    public async Task<bool> AddPhoneAsync(int teacherId, string number)
    {
        var teacher = await unitOfWork.Teachers.GetByIdAsync(teacherId);
        if (teacher == null) return false;
        var phone = new TeacherPhone { Number = number, TeacherId = teacherId };
        await unitOfWork.TeacherPhones.AddAsync(phone);
        await unitOfWork.SaveChangesAsync();
        return true;

    }


    public async Task<bool> AssignStudentAsync(int teacherId, int studentId)
    {
        var teacher = await unitOfWork.Teachers.GetByIdAsync(teacherId);
        if (teacher == null) return false;
        var student = await unitOfWork.Students.GetByIdAsync(studentId);
        if (student == null) return false;
        var exists = await unitOfWork.TeacherStudents.Query()
            .AnyAsync(ts => ts.TeacherId == teacherId && ts.StudentId == studentId);
        if (exists) return false;
        await unitOfWork.TeacherStudents.AddAsync(new TeacherStudent { TeacherId = teacherId, StudentId = studentId });
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AssignSubjectAsync(int teacherId, int subjectId)
    {
        var teacher = await unitOfWork.Teachers.GetByIdAsync(teacherId);
        if (teacher == null) return false;
        var subject = await unitOfWork.Subjects.GetByIdAsync(subjectId);
        if (subject == null) return false;
        var exists = await unitOfWork.TeacherSubjects.Query()
            .AnyAsync(ts => ts.TeacherId == teacherId && ts.SubjectId == subjectId);
        if (exists) return false;
        await unitOfWork.TeacherSubjects.AddAsync(new TeacherSubject { TeacherId = teacherId, SubjectId = subjectId });
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<TeacherDto?> CreateAsync(TeacherCreateDto dto)
    {
        var university = await unitOfWork.Universities.GetByIdAsync(dto.UniversityId);
        if (university == null) return null;

        var teacher = new Teacher
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            UniversityId = dto.UniversityId,
            Phones = dto.Phones.Select(number => new TeacherPhone { Number = number }).ToList()


        };
        await unitOfWork.Teachers.AddAsync(teacher);
        await unitOfWork.SaveChangesAsync();
        return new TeacherDto
        {
            Id = teacher.Id,
            FirstName = teacher.FirstName,
            LastName = teacher.LastName,
            Email = teacher.Email,
            UniversityId = teacher.UniversityId,
            Phones = teacher.Phones.Select(p => new PhoneDto { Id = p.Id, Number = p.Number }).ToList()
        };

    }

    public async Task<bool> DeleteAsync(int id)
    {
        var teacher = await unitOfWork.Teachers.GetByIdAsync(id);
        if (teacher == null) return false;
        unitOfWork.Teachers.Delete(teacher);
        await unitOfWork.SaveChangesAsync();
        return true;

    }

    public async Task<List<TeacherDto>> GetAllAsync(PaginationParams p)
    {
        var allTeacher = await unitOfWork.Teachers.Query()
         .Include(t => t.Phones)
         .OrderBy(t => t.Id)
         .Select(t => new TeacherDto
         {
             Id = t.Id,
             FirstName = t.FirstName,
             LastName = t.LastName,
             Email = t.Email,
             UniversityId = t.UniversityId,
             Phones = t.Phones.Select(ph => new PhoneDto { Id = ph.Id, Number = ph.Number }).ToList()
         })
         .ToPagedAsync(p);
        return allTeacher;
    }
    

    public async Task<TeacherDto?> GetByIdAsync(int id)
    {
        var teacher = await unitOfWork.Teachers.Query()
            .Include(t => t.Phones)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (teacher == null) return null;
        return new TeacherDto
        {
            Id = teacher.Id,
            FirstName = teacher.FirstName,
            LastName = teacher.LastName,
            Email = teacher.Email,
            UniversityId = teacher.UniversityId,
            Phones = teacher.Phones.Select(p => new PhoneDto { Id = p.Id, Number = p.Number }).ToList()
        };

    }


    

    public async Task<List<StudentDto>> GetStudentsAsync(int teacherId, PaginationParams p)
    {
        var students = await unitOfWork.TeacherStudents.Query()
            .Where(x => x.TeacherId == teacherId)
            .OrderBy(x => x.StudentId)
            .Select(x => new StudentDto
            {
                Id = x.Student.Id,
                FirstName = x.Student.FirstName,
                LastName = x.Student.LastName,
                Email = x.Student.Email,
                UniversityId = x.Student.UniversityId
            })
            .ToPagedAsync(p);
        return students;
    }



    public async Task<List<SubjectDto>> GetSubjectsAsync(int teacherId, PaginationParams p)
    {
        var allSubject =  await unitOfWork.TeacherSubjects.Query()
            .Where(x => x.TeacherId == teacherId)
            .OrderBy(x => x.SubjectId)
            .Select(x => new SubjectDto
            {
                Id = x.Subject.Id,
                Name = x.Subject.Name
            })
            .ToPagedAsync(p);
        return allSubject;
    }


    public async Task<bool> UpdateAsync(int id, TeacherCreateDto dto)
    {
        var teacher = await unitOfWork.Teachers.GetByIdAsync(id);
        if (teacher == null) return false;
        var university = await unitOfWork.Universities.GetByIdAsync(dto.UniversityId);
        if (university == null) return false;

        teacher.FirstName = dto.FirstName;
        teacher.LastName = dto.LastName;
        teacher.Email = dto.Email;
        teacher.UniversityId = dto.UniversityId;

        unitOfWork.Teachers.Update(teacher);
        await unitOfWork.SaveChangesAsync();
        return true;

    }
}