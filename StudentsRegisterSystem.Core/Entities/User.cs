using StudentsRegisterSystem.Core.Entities.Common;
using StudentsRegisterSystem.Core.Enum;

namespace StudentsRegisterSystem.Core.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public UserRole Role { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
}
