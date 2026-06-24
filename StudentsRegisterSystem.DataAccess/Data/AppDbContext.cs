using Microsoft.EntityFrameworkCore;
using StudentsRegisterSystem.Core.Entities;
using System.Reflection.Emit;

namespace StudentsRegisterSystem.DataAccess.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<University> Universities => Set<University>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<TeacherPhone> TeacherPhones => Set<TeacherPhone>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<TeacherSubject> TeacherSubjects => Set<TeacherSubject>();
    public DbSet<TeacherStudent> TeacherStudents => Set<TeacherStudent>();

    public DbSet<User> Users => Set<User>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TeacherPhone>()
            .HasOne(p => p.Teacher).WithMany(t => t.Phones)
            .HasForeignKey(p => p.TeacherId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TeacherSubject>()
            .HasIndex(x => new { x.TeacherId, x.SubjectId }).IsUnique();


        modelBuilder.Entity<TeacherSubject>()
            .HasOne(x => x.Teacher).WithMany(t => t.Subjects)
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Cascade);


        modelBuilder.Entity<TeacherSubject>()
            .HasOne(x => x.Subject).WithMany(s => s.Teachers)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TeacherStudent>()
            .HasIndex(x => new { x.TeacherId, x.StudentId }).IsUnique();

        modelBuilder.Entity<TeacherStudent>()
            .HasOne(x => x.Teacher).WithMany(t => t.Students)
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Cascade);


        modelBuilder.Entity<TeacherStudent>()
            .HasOne(x => x.Student).WithMany(s => s.Teachers)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
        .HasIndex(u => u.Username)
        .IsUnique();

        base.OnModelCreating(modelBuilder);

    }
}