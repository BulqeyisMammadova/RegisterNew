
using StudentsRegisterSystem.Core.Enum;

namespace StudentsRegisterSystem.Business.DTOs;

public class RegisterDto
{
    public string FullName { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public UserRole Role { get; set; }
}

public class LoginDto
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
}
public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Username { get; set; } = null!;
    public UserRole Role { get; set; }
}


