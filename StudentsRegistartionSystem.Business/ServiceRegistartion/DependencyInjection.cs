using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentsRegisterSystem.Business.Services.Abstarctions;
using StudentsRegisterSystem.Business.Services.Implementations;

namespace StudentsRegisterSystem.Business.ServiceRegistartion;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services,IConfiguration configuration)
    {

        var jwtOptions = configuration.GetSection("JWTOptions").Get<DTOs.JWTOptions>() ?? new();
        services.AddAuthentication(config =>
        {
            config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

        }).AddJwtBearer(opt =>
        {
            opt.TokenValidationParameters = new()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,
                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
            };
        });








        services.AddScoped<IUniversityService, UniversityService>();
        services.AddScoped<ISubjectService, SubjectService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<ITeacherService, TeacherService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IJWTService, JWTService>();
        return services;
    }
}