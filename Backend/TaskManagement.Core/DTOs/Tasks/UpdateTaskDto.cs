using System.ComponentModel.DataAnnotations;
using TaskManagement.Core.Enums;

namespace TaskManagement.Core.DTOs.Tasks;

/// <summary>
/// Task update karte waqt bheja jane wala data (PUT = poora task dobara bhejna).
/// </summary>
public class UpdateTaskDto
{
    [Required(ErrorMessage = "Title zaroori hai.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Title 3 se 200 characters ka hona chahiye.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Description 2000 characters se zyada nahi ho sakti.")]
    public string? Description { get; set; }

    [EnumDataType(typeof(TaskItemStatus), ErrorMessage = "Status must be Pending, InProgress or Completed.")]
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending; // POST jaisa default

    [EnumDataType(typeof(TaskPriority), ErrorMessage = "Priority must be Low, Medium or High.")]
    public TaskPriority Priority { get; set; } = TaskPriority.Medium; // POST jaisa default

    public DateTime? DueDate { get; set; }

    public int? CategoryId { get; set; }

    public int? AssignedToUserId { get; set; }
}
