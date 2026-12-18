using TaskManagement.Core.Enums;

namespace TaskManagement.Core.Entities;

/// <summary>
/// Database ki "Tasks" table.
/// Naam "TaskItem" rakha hai kyunki "Task" C# mein pehle se ek built-in class hai
/// (System.Threading.Tasks.Task), aur dono naam takra jate.
/// </summary>
public class TaskItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    /// <summary>Assignment: "add due dates". Optional hai.</summary>
    public DateTime? DueDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // ---- Foreign keys (doosri tables se rishta) ----

    /// <summary>Kis category mein hai (optional).</summary>
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    /// <summary>Kis user ko assign hai. Assignment: "Assign tasks to users".</summary>
    public int? AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }

    /// <summary>Kis user ne banaya.</summary>
    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
}
