using Microsoft.EntityFrameworkCore;
using StudentsRegisterSystem.Business.DTOs;
using StudentsRegisterSystem.Business.Services.Abstarctions;
using StudentsRegisterSystem.Core.Entities;
using StudentsRegisterSystem.DataAccess.Repositories.Abstarctions;
using System.Security.Claims;

namespace StudentsRegisterSystem.Business.Services.Implementations;

internal class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJWTService _jwtService;
    public AuthService(IUnitOfWork unitOfWork, IJWTService jwtService)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
    }

    public async Task<AccessTokenDto?> RefreshTokenAsync(string refreshToken)
    {
        var user = await _unitOfWork.Users.Query()
            .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken && u.RefreshTokenExpiry > DateTime.UtcNow);
        if (user == null) return null;

        var newToken = await CreateRefreshToken(user);
        return newToken;
    }

    public async Task<UserDto?> RegisterAsync(RegisterDto dto)
    {
        var userExists = await _unitOfWork.Users.Query()
            .AnyAsync(u => u.Username == dto.Username);
        if (userExists) return null;

        if(dto.Password.Length < 6 || !dto.Password.Any(char.IsDigit) || !dto.Password.Any(char.IsLetter)) return null;
        


        var user = new User
        {
            Username = dto.Username,
            FullName = dto.FullName,
            Role = dto.Role,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();
        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Username = user.Username,
            Role = user.Role
        };
    }

   

    async Task<AccessTokenDto?> IAuthService.LoginAsync(LoginDto dto)
    {
        var user = await _unitOfWork.Users.Query()
             .FirstOrDefaultAsync(u => u.Username == dto.Username);
        if (user == null) return null;

        var isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
        if (!isPasswordValid) return null;

        AccessTokenDto token = await CreateRefreshToken(user);
        return token;

    }

    private async Task<AccessTokenDto> CreateRefreshToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = _jwtService.CreateAccessToken(claims);

        user.RefreshToken = token.RefreshToken;
        user.RefreshTokenExpiry = token.RefreshTokenDate;

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();
        return token;
    }
}