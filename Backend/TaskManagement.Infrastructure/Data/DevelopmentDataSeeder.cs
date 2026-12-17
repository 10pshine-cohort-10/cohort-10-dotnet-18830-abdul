using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaskManagement.Core.Common;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Infrastructure.Data;

/// <summary>
/// Demo accounts aur sample tasks SIRF Development run mein banata hai (Program.cs isay
/// sirf tab call karta hai jab app.Environment.IsDevelopment() ho).
/// - Source code mein koi password nahi: passwords DemoAccountOptions (user-secrets) se aate hain.
///   Password set na ho to us ka account banta hi nahi.
/// - Jo account missing ho, har Development run usay dobara bana deta hai. Is liye kisi bhi database
///   par jo production use karta hai, Development run kabhi na chalayein.
/// - Har account alag check hota hai; pehle se maujood account ka password ya role kabhi nahi badalta.
/// - Users aur tasks ek hi transaction mein save hote hain: kuch fail ho to sab rollback.
/// </summary>
public static class DevelopmentDataSeeder
{
    public const string AdminEmail = "admin@taskmanager.com";
    public const string UserEmail = "user@taskmanager.com";

    public static async Task SeedAsync(AppDbContext context, IPasswordHasher passwordHasher, DemoAccountOptions options,
        ILogger logger, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(passwordHasher);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(logger);

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var now = DateTime.UtcNow;
        var createdAccounts = new List<string>();

        var admin = await context.Users.FirstOrDefaultAsync(u => u.Email == AdminEmail, cancellationToken);
        if (admin is null && IsUsablePassword(options.AdminPassword, "DemoData:AdminPassword", logger))
        {
            admin = new User
            {
                FullName = "System Admin",
                Email = AdminEmail,
                PasswordHash = passwordHasher.Hash(options.AdminPassword!),
                Role = UserRole.Admin,
                CreatedAt = now
            };
            context.Users.Add(admin);
            createdAccounts.Add(AdminEmail);
        }

        var demoUser = await context.Users.FirstOrDefaultAsync(u => u.Email == UserEmail, cancellationToken);
        if (demoUser is null && IsUsablePassword(options.UserPassword, "DemoData:UserPassword", logger))
        {
            demoUser = new User
            {
                FullName = "Demo User",
                Email = UserEmail,
                PasswordHash = passwordHasher.Hash(options.UserPassword!),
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

        // Sample tasks sirf tab jab dono demo accounts maujood hon aur un ke koi tasks pehle se na hon
        var createdTasks = 0;
        if (admin is not null && demoUser is not null &&
            !await context.Tasks.AnyAsync(t => t.CreatedByUserId == admin.Id || t.CreatedByUserId == demoUser.Id, cancellationToken))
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

        await transaction.CommitAsync(cancellationToken);

        if (createdAccounts.Count > 0 || createdTasks > 0)
        {
            logger.LogWarning(
                "Development demo data created. Accounts: {Accounts}. Sample tasks: {TaskCount}. Never run Development against a database that production uses.",
                createdAccounts.Count > 0 ? string.Join(", ", createdAccounts) : "none (already existed)", createdTasks);
        }
    }

    /// <summary>Password set hai aur rules (8 characters se kam nahi, 72 bytes se zyada nahi) poore karta hai?</summary>
    private static bool IsUsablePassword(string? password, string settingName, ILogger logger)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation(
                "Demo account skipped: {Setting} is not set. Set it with: dotnet user-secrets set \"{Setting}\" \"<your password>\" --project TaskManagement.API",
                settingName, settingName);
            return false;
        }

        if (password.Length < PasswordRules.MinLength || !PasswordRules.IsWithinBcryptLimit(password))
        {
            logger.LogWarning(
                "Demo account skipped: {Setting} must be {Min} characters to {Max} bytes long.",
                settingName, PasswordRules.MinLength, PasswordRules.MaxBytes);
            return false;
        }

        return true;
    }
}
