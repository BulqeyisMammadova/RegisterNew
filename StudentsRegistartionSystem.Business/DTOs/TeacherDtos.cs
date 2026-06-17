namespace StudentsRegisterSystem.Business.DTOs;

public class PhoneDto
{
    public int Id { get; set; }
    public string Number { get; set; } = null!;
}

public class TeacherCreateDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int UniversityId { get; set; }
    public List<string> Phones { get; set; } = new();
}

public class TeacherDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int UniversityId { get; set; }
    public List<PhoneDto> Phones { get; set; } = new();
}