using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;

namespace TaskManagement.Infrastructure.Data;

/// <summary>
/// DbContext = C# code aur SQL Server database ke beech ka pul.
/// Har DbSet ek table hai. EF Core is class ko dekh kar tables banata hai.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------- Users table ----------
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.HasIndex(u => u.Email).IsUnique(); // ek email se ek hi account
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).HasConversion<string>().HasMaxLength(20); // DB mein "Admin"/"User" text
        });

        // ---------- Categories table ----------
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name).IsRequired().HasMaxLength(50);
            entity.HasIndex(c => c.Name).IsUnique();
            entity.Property(c => c.Description).HasMaxLength(250);
        });

        // ---------- Tasks table ----------
        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.ToTable("Tasks");
            entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
            entity.Property(t => t.Description).HasMaxLength(2000);
            entity.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(t => t.Priority).HasConversion<string>().HasMaxLength(20);

            // Category delete ho to task delete na ho, sirf CategoryId NULL ho jaye
            entity.HasOne(t => t.Category)
                  .WithMany(c => c.Tasks)
                  .HasForeignKey(t => t.CategoryId)
                  .OnDelete(DeleteBehavior.SetNull);

            // Assigned user delete ho to task rahe, AssignedToUserId NULL ho jaye
            entity.HasOne(t => t.AssignedToUser)
                  .WithMany(u => u.AssignedTasks)
                  .HasForeignKey(t => t.AssignedToUserId)
                  .OnDelete(DeleteBehavior.SetNull);

            // Banane wale user ko delete karne se roko jab tak uske tasks hain.
            // (SQL Server ek table par do cascade raaste allow nahi karta.)
            entity.HasOne(t => t.CreatedByUser)
                  .WithMany(u => u.CreatedTasks)
                  .HasForeignKey(t => t.CreatedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    /// <summary>
    /// Shuru ka sample data, taake database khaali na ho aur testing aasan ho.
    /// Values fixed hain (DateTime.UtcNow nahi), warna har migration par EF ko lagega data badal gaya.
    /// </summary>
    private static void SeedData(ModelBuilder modelBuilder)
    {
        var seedDate = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

        // Test passwords: admin@taskmanager.com = Admin@123, user@taskmanager.com = User@123
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                FullName = "System Admin",
                Email = "admin@taskmanager.com",
                PasswordHash = "$2a$11$ZH5ks8Ju9ol2WCEGAU1l0uHibwFJrAxeoG2TmXWJkSU5l4JlX/Fa.",
                Role = UserRole.Admin,
                CreatedAt = seedDate
            },
            new User
            {
                Id = 2,
                FullName = "Demo User",
                Email = "user@taskmanager.com",
                PasswordHash = "$2a$11$zatyWJ097w8NmeST3Hww4.PsjrD1ufmSmknbVTqXvUazVCcFx6TBC",
                Role = UserRole.User,
                CreatedAt = seedDate
            });

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Work", Description = "Office aur project ke kaam" },
            new Category { Id = 2, Name = "Personal", Description = "Zaati kaam" },
            new Category { Id = 3, Name = "Study", Description = "Parhai aur seekhna" });

        modelBuilder.Entity<TaskItem>().HasData(
            new TaskItem
            {
                Id = 1,
                Title = "Setup project structure",
                Description = "Layered solution banana aur Git initialize karna",
                Status = TaskItemStatus.Completed,
                Priority = TaskPriority.High,
                CategoryId = 1,
                AssignedToUserId = 2,
                CreatedByUserId = 1,
                DueDate = new DateTime(2026, 12, 13, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = seedDate
            },
            new TaskItem
            {
                Id = 2,
                Title = "Design database schema",
                Description = "Users, Tasks aur Categories tables",
                Status = TaskItemStatus.InProgress,
                Priority = TaskPriority.High,
                CategoryId = 1,
                AssignedToUserId = 2,
                CreatedByUserId = 1,
                DueDate = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = seedDate
            },
            new TaskItem
            {
                Id = 3,
                Title = "Learn React basics",
                Description = "Components, props aur state",
                Status = TaskItemStatus.Pending,
                Priority = TaskPriority.Medium,
                CategoryId = 3,
                AssignedToUserId = 2,
                CreatedByUserId = 2,
                DueDate = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = seedDate
            });
    }
}
