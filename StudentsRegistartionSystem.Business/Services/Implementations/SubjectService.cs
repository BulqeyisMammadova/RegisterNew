using Microsoft.EntityFrameworkCore;
using StudentsRegisterSystem.Business.DTOs;
using StudentsRegisterSystem.Business.Extensions;
using StudentsRegisterSystem.Business.Services.Abstarctions;
using StudentsRegisterSystem.Core.Entities;
using StudentsRegisterSystem.DataAccess.Repositories.Abstarctions;

namespace StudentsRegisterSystem.Business.Services.Implementations;

public class SubjectService(IUnitOfWork unitOfWork) : ISubjectService
{
    public async Task<SubjectDto> CreateAsync(SubjectCreateDto dto)
    {
        var subject = new Subject()
        {
            Name = dto.Name,
        };
        await unitOfWork.Subjects.AddAsync(subject);
        await unitOfWork.SaveChangesAsync();
        return new SubjectDto()
        {
            Id = subject.Id,
            Name = subject.Name,
        };

    }

    public async Task<bool> DeleteAsync(int id)
    {
        var subject = await unitOfWork.Subjects.GetByIdAsync(id);
        if (subject == null) return false;
        var teacherSubjects = await unitOfWork.TeacherSubjects.Query()
           .Where(ts => ts.SubjectId == id)
           .ToListAsync();
        foreach (var ts in teacherSubjects)
        {
            unitOfWork.TeacherSubjects.Delete(ts);
        }
        unitOfWork.Subjects.Delete(subject);
        await unitOfWork.SaveChangesAsync();
        return true;

    }

    public async Task<List<SubjectDto>> GetAllAsync(PaginationParams p)
    {
        var allSubject = await unitOfWork.Subjects.Query()
                        .OrderBy(s => s.Id)
                        .Select(s => new SubjectDto { Id = s.Id, Name = s.Name })
                        .ToPagedAsync(p);
        return allSubject;
    }
    



    public async Task<SubjectDto?> GetByIdAsync(int id)
    {
        var subject = await unitOfWork.Subjects.GetByIdAsync(id);
        if (subject == null) return null;
        return new SubjectDto()
        {
            Id = subject.Id,
            Name = subject.Name
        };
    }

    public async Task<bool> UpdateAsync(int id, SubjectCreateDto dto)
    {
        var subject = await unitOfWork.Subjects.GetByIdAsync(id);
        if (subject == null) return false;
        subject.Name = dto.Name;
        unitOfWork.Subjects.Update(subject);
        await unitOfWork.SaveChangesAsync();
        return true;


    }


    public async Task<List<TeacherDto>> GetTeachersAsync(int subjectId)
    {
        var teacherSubjects = await unitOfWork.TeacherSubjects.Query()
            .Include(ts => ts.Teacher)
            .ThenInclude(t => t.Phones)
            .Where(ts => ts.SubjectId == subjectId)
            .ToListAsync();

        return teacherSubjects.Select(t => new TeacherDto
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