using StudentsRegisterSystem.Core.Entities.Common;

namespace StudentsRegisterSystem.Core.Entities;

public class Subject : BaseEntity
{
    public string Name { get; set; } = null!;
    public ICollection<TeacherSubject> Teachers { get; set; } = new List<TeacherSubject>();
}
