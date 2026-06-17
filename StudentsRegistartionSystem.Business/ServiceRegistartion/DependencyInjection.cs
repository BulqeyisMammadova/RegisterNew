using Microsoft.Extensions.DependencyInjection;
using StudentsRegisterSystem.Business.Services.Abstarctions;
using StudentsRegisterSystem.Business.Services.Implementations;

namespace StudentsRegisterSystem.Business.ServiceRegistartion;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddScoped<IUniversityService, UniversityService>();
        services.AddScoped<ISubjectService, SubjectService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<ITeacherService, TeacherService>();
        return services;
    }
}