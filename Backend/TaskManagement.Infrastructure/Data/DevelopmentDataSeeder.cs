using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Infrastructure.Data;

/// <summary>
/// Demo accounts aur sample tasks SIRF Development run mein banata hai (Program.cs isay
/// sirf tab call karta hai jab app.Environment.IsDevelopment() ho).
/// - Migration/seed data mein koi user nahi hai. Lekin jis database mein Development run hua,
///   us mein ye accounts maujood hote hain, is liye aisa database kabhi production mein use na karein.
/// - Password ka hash code mein likha hua nahi; run time par IPasswordHasher se banta hai.
/// - Har account alag check hota hai; sirf jo maujood nahi wahi banta hai. Pehle se registered
///   account ka password ya role kabhi nahi badalta (koi account promote nahi hota).
/// - Users aur tasks ek hi transaction mein save hote hain: kuch fail ho to sab rollback,
///   taake agli startup par dobara koshish ho.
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

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var now = DateTime.UtcNow;
        var createdAccounts = new List<string>();

        // Har account alag dhoondo; sirf jo nahi hai wahi banao
        var admin = await context.Users.FirstOrDefaultAsync(u => u.Email == AdminEmail, cancellationToken);
        if (admin is null)
        {
            admin = new User
            {
                FullName = "System Admin",
                Email = AdminEmail,
                PasswordHash = passwordHasher.Hash(AdminPassword),
                Role = UserRole.Admin,
                CreatedAt = now
            };
            context.Users.Add(admin);
            createdAccounts.Add(AdminEmail);
        }

        var demoUser = await context.Users.FirstOrDefaultAsync(u => u.Email == UserEmail, cancellationToken);
        if (demoUser is null)
        {
            demoUser = new User
            {
                FullName = "Demo User",
                Email = UserEmail,
                PasswordHash = passwordHasher.Hash(UserPassword),
                Role = UserRole.User,
                CreatedAt = now
            };
            context.Users.Add(demoUser);
            createdAccounts.Add(UserEmail);
        }

        if (createdAccounts.Count > 0)
        {
            await context.SaveChangesAsync(cancellationToken); // Ids milti hain (transaction abhi commit nahi hui)
        }

        // Sample tasks sirf tab jab in accounts ke koi tasks pehle se na hon
        var hasSampleTasks = await context.Tasks.AnyAsync(
            t => t.CreatedByUserId == admin.Id || t.CreatedByUserId == demoUser.Id, cancellationToken);

        var createdTasks = 0;
        if (!hasSampleTasks)
        {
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
            createdTasks = 3;
        }

        // Dono saves ek saath pakke; isse pehle exception aaye to transaction khud rollback ho jati hai
        await transaction.CommitAsync(cancellationToken);

        if (createdAccounts.Count > 0 || createdTasks > 0)
        {
            logger.LogWarning(
                "Development demo data created. Accounts: {Accounts}. Sample tasks: {TaskCount}. Never use this database in production.",
                createdAccounts.Count > 0 ? string.Join(", ", createdAccounts) : "none (already existed)", createdTasks);
        }
    }
}
