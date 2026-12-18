using TaskManagement.Core.Enums;

namespace TaskManagement.Core.Entities;

/// <summary>
/// Database ki "Users" table. Har property ek column ban jati hai.
/// </summary>
public class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Password kabhi plain text mein save nahi hota, sirf uska BCrypt hash.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.User;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties: EF Core inse related tasks load kar sakta hai.
    public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();

    public ICollection<TaskItem> CreatedTasks { get; set; } = new List<TaskItem>();
}
