using StudentsRegisterSystem.Core.Entities.Common;

namespace StudentsRegisterSystem.Core.Entities;

public class TeacherPhone : BaseEntity
{
    public string Number { get; set; } = null!;
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

}
