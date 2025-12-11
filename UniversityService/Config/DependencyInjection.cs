using Microsoft.EntityFrameworkCore;
using UniversityService.Modules.General.Repository;
using UniversityService.Modules.General.Service;

namespace UniversityService.Config;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseMongoDB(
                configuration.GetConnectionString("MongoDbConnection") ?? "mongodb://localhost:27017/",
                configuration.GetValue<string>("ConnectionStrings:DatabaseName") ?? "UniversityDb"
            ));

        services.AddScoped<RectorateRepository>();
        services.AddScoped<GeneralSecretariatRepository>();
        services.AddScoped<DirectorateRepository>();
        services.AddScoped<BranchRepository>();
        services.AddScoped<FacultyRepository>();
        services.AddScoped<DepartmentRepository>();

        services.AddScoped<RectorateService>();
        services.AddScoped<GeneralSecretariatService>();
        services.AddScoped<DirectorateService>();
        services.AddScoped<BranchService>();
        services.AddScoped<FacultyService>();
        services.AddScoped<DepartmentService>();

        return services;
    }
}
