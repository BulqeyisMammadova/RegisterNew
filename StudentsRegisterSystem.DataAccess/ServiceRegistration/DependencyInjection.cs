using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentsRegisterSystem.DataAccess.Data;
using StudentsRegisterSystem.DataAccess.Repositories.Abstarctions;
using StudentsRegisterSystem.DataAccess.Repositories.Implementations;

namespace StudentsRegisterSystem.DataAccess.ServiceRegistration;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}