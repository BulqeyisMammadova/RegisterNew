using StudentsRegisterSystem.Core.Entities;

namespace StudentsRegisterSystem.DataAccess.Repositories.Abstarctions;

public interface IUnitOfWork
{
    IGenericRepository<University> Universities { get; }
    IGenericRepository<Student> Students { get; }
    IGenericRepository<Teacher> Teachers { get; }
    IGenericRepository<TeacherPhone> TeacherPhones { get; }
    IGenericRepository<Subject> Subjects { get; }
    IGenericRepository<TeacherSubject> TeacherSubjects { get; }
    IGenericRepository<TeacherStudent> TeacherStudents { get; }
    IGenericRepository<User> Users { get; }
    Task<int> SaveChangesAsync();
}
