using StudentsRegisterSystem.Business.DTOs;

namespace StudentsRegisterSystem.Business.Services.Abstarctions;

public interface IAuthService
{
    Task<UserDto?> RegisterAsync(RegisterDto registerDto);
    Task<AccessTokenDto?> LoginAsync(LoginDto dto);
    Task<AccessTokenDto?> RefreshTokenAsync(string refreshToken);
    
}
