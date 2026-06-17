using StudentsRegisterSystem.Core.Entities.Common;

namespace StudentsRegisterSystem.Core.Entities;

public class University : BaseEntity
{
    public string Name { get; set; } = null!;
    public ICollection<Student> Students { get; set; } = new List<Student>();
    public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
