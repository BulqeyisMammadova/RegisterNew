using StudentsRegisterSystem.Core.Entities.Common;

namespace StudentsRegisterSystem.Core.Entities;

public class TeacherStudent : BaseEntity
{
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
}
