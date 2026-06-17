using StudentsRegisterSystem.Core.Entities.Common;

namespace StudentsRegisterSystem.Core.Entities;

public class Student : BaseEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int UniversityId { get; set; }
    public University University { get; set; } = null!;
    public ICollection<TeacherStudent> Teachers { get; set; } = new List<TeacherStudent>();

}
