using StudentsRegisterSystem.Business.DTOs;
using System.Security.Claims;

namespace StudentsRegisterSystem.Business.Services.Abstarctions;

public interface IJWTService
{
    AccessTokenDto CreateAccessToken(List<Claim> claims);
}
