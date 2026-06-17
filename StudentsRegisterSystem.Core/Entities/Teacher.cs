using StudentsRegisterSystem.Core.Entities.Common;

namespace StudentsRegisterSystem.Core.Entities;

public class Teacher : BaseEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int UniversityId { get; set; }
    public University University { get; set; } = null!;
    public ICollection<TeacherPhone> Phones { get; set; } = new List<TeacherPhone>();
    public ICollection<TeacherSubject> Subjects { get; set; } = new List<TeacherSubject>();
    public ICollection<TeacherStudent> Students { get; set; } = new List<TeacherStudent>();
}
