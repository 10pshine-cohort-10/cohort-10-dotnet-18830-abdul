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
    /// Sirf categories seed hoti hain (inmein koi khatra nahi).
    /// Demo users aur sample tasks yahan NAHI hain: wo sirf Development mode mein
    /// DevelopmentDataSeeder banata hai (passwords user-secrets se), taake schema mein koi hard-coded account na ho.
    /// </summary>
    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Work", Description = "Office aur project ke kaam" },
            new Category { Id = 2, Name = "Personal", Description = "Zaati kaam" },
            new Category { Id = 3, Name = "Study", Description = "Parhai aur seekhna" });
    }
}
