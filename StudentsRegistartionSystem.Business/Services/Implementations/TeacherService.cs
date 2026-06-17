using Microsoft.EntityFrameworkCore;
using StudentsRegisterSystem.Business.DTOs;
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

    public async Task<List<TeacherDto>> GetAllAsync()
    {
        var teachers = await unitOfWork.Teachers.Query()
            .Include(teacher => teacher.Phones)
            .ToListAsync();
        return teachers.Select(teacher => new TeacherDto
        {
            Id = teacher.Id,
            FirstName = teacher.FirstName,
            LastName = teacher.LastName,
            Email = teacher.Email,
            UniversityId = teacher.UniversityId,
            Phones = teacher.Phones.Select(phone => new PhoneDto
            {
                Id = phone.Id,
                Number = phone.Number
            }).ToList()
        }).ToList();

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


    public async Task<List<StudentDto>> GetStudentsAsync(int teacherId)
    {
        var students = await unitOfWork.TeacherStudents.Query()
            .Include(x => x.Student)
            .Where(x => x.TeacherId == teacherId)
            .ToListAsync();

        return students.Select(s => new StudentDto
        {
            Id = s.Student.Id,
            FirstName = s.Student.FirstName,
            LastName = s.Student.LastName,
            Email = s.Student.Email,
            UniversityId = s.Student.UniversityId
        }).ToList();
    }




    public async Task<List<SubjectDto>> GetSubjectsAsync(int teacherId)
    {
        var subjects = await unitOfWork.TeacherSubjects.Query().Include(x => x.Subject).Where(x => x.TeacherId == teacherId)
             .ToListAsync();
        return subjects.Select(s => new SubjectDto
        {
            Id = s.Subject.Id,
            Name = s.Subject.Name
        }).ToList();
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