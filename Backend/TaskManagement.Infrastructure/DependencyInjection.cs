using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Repositories;
using TaskManagement.Infrastructure.Security;

namespace TaskManagement.Infrastructure;

/// <summary>
/// Infrastructure layer ki saari services ek jagah register hoti hain.
/// Program.cs bas builder.Services.AddInfrastructure(...) likhta hai.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

        // "Jab bhi koi ITaskRepository maange, use TaskRepository do."
        // Scoped = har HTTP request ke liye ek naya object.
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        // Singleton = poori app ke liye ek hi object (iska koi state nahi hai)
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

        return services;
    }
}
