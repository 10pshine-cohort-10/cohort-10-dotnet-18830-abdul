using TaskManagement.Core.Enums;

namespace TaskManagement.Core.DTOs.Tasks;

/// <summary>
/// API jo task wapas bhejta hai. IDs ke saath naam bhi (CategoryName, AssignedToUserName),
/// taake React frontend ko alag se dhoondna na pade. PasswordHash jaisi cheez kabhi bahar nahi jati.
/// </summary>
public class TaskResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }

    public int? AssignedToUserId { get; set; }
    public string? AssignedToUserName { get; set; }

    public int CreatedByUserId { get; set; }
    public string? CreatedByUserName { get; set; }
}
