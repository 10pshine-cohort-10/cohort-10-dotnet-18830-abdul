using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Infrastructure.Data;

/// <summary>
/// Demo accounts aur sample tasks SIRF Development mode mein banata hai (Program.cs isay
/// sirf tab call karta hai jab app.Environment.IsDevelopment() ho).
/// - Migration/seed data mein koi user nahi hai, is liye kisi server par Admin@123 wala account kabhi nahi banta.
/// - Password ka hash code mein likha hua nahi; run time par IPasswordHasher se banta hai.
/// - Dobara chalne par kuch duplicate nahi hota (pehle check karta hai ke demo admin maujood hai ya nahi).
/// Production mein admin account kisi private tareeqe (jaise DBA script) se banaya jaye.
/// </summary>
public static class DevelopmentDataSeeder
{
    public const string AdminEmail = "admin@taskmanager.com";
    public const string AdminPassword = "Admin@123";
    public const string UserEmail = "user@taskmanager.com";
    public const string UserPassword = "User@123";

    public static async Task SeedAsync(AppDbContext context, IPasswordHasher passwordHasher, ILogger logger,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(passwordHasher);
        ArgumentNullException.ThrowIfNull(logger);

        if (await context.Users.AnyAsync(u => u.Email == AdminEmail, cancellationToken))
        {
            return; // pehle se bana hua hai
        }

        var now = DateTime.UtcNow;
        var admin = new User
        {
            FullName = "System Admin",
            Email = AdminEmail,
            PasswordHash = passwordHasher.Hash(AdminPassword),
            Role = UserRole.Admin,
            CreatedAt = now
        };
        var demoUser = new User
        {
            FullName = "Demo User",
            Email = UserEmail,
            PasswordHash = passwordHasher.Hash(UserPassword),
            Role = UserRole.User,
            CreatedAt = now
        };

        context.Users.AddRange(admin, demoUser);
        await context.SaveChangesAsync(cancellationToken);

        var work = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Work", cancellationToken);
        var study = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Study", cancellationToken);

        context.Tasks.AddRange(
            new TaskItem
            {
                Title = "Setup project structure",
                Description = "Layered solution banana aur Git initialize karna",
                Status = TaskItemStatus.Completed,
                Priority = TaskPriority.High,
                CategoryId = work?.Id,
                AssignedToUserId = demoUser.Id,
                CreatedByUserId = admin.Id,
                DueDate = now.Date.AddDays(1),
                CreatedAt = now
            },
            new TaskItem
            {
                Title = "Design database schema",
                Description = "Users, Tasks aur Categories tables",
                Status = TaskItemStatus.InProgress,
                Priority = TaskPriority.High,
                CategoryId = work?.Id,
                AssignedToUserId = demoUser.Id,
                CreatedByUserId = admin.Id,
                DueDate = now.Date.AddDays(3),
                CreatedAt = now
            },
            new TaskItem
            {
                Title = "Learn React basics",
                Description = "Components, props aur state",
                Status = TaskItemStatus.Pending,
                Priority = TaskPriority.Medium,
                CategoryId = study?.Id,
                AssignedToUserId = demoUser.Id,
                CreatedByUserId = demoUser.Id,
                DueDate = now.Date.AddDays(10),
                CreatedAt = now
            });

        await context.SaveChangesAsync(cancellationToken);

        logger.LogWarning(
            "Development demo data created: {AdminEmail} (Admin) and {UserEmail} (User) with 3 sample tasks. These accounts are never created outside Development.",
            AdminEmail, UserEmail);
    }
}
