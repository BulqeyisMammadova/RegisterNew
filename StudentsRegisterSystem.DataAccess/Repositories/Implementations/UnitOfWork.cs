using StudentsRegisterSystem.Core.Entities;
using StudentsRegisterSystem.DataAccess.Data;
using StudentsRegisterSystem.DataAccess.Repositories.Abstarctions;

namespace StudentsRegisterSystem.DataAccess.Repositories.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IGenericRepository<University> Universities { get; }
    public IGenericRepository<Student> Students { get; }
    public IGenericRepository<Teacher> Teachers { get; }
    public IGenericRepository<TeacherPhone> TeacherPhones { get; }
    public IGenericRepository<Subject> Subjects { get; }
    public IGenericRepository<TeacherSubject> TeacherSubjects { get; }
    public IGenericRepository<TeacherStudent> TeacherStudents { get; }
    public IGenericRepository<User> Users { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Universities = new GenericRepository<University>(context);
        Students = new GenericRepository<Student>(context);
        Teachers = new GenericRepository<Teacher>(context);
        TeacherPhones = new GenericRepository<TeacherPhone>(context);
        Subjects = new GenericRepository<Subject>(context);
        TeacherSubjects = new GenericRepository<TeacherSubject>(context);
        TeacherStudents = new GenericRepository<TeacherStudent>(context);
        Users = new GenericRepository<User>(context);
    }

    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
}
