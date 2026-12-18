using System.ComponentModel.DataAnnotations;
using TaskManagement.Core.Enums;

namespace TaskManagement.Core.DTOs.Tasks;

/// <summary>
/// DTO = Data Transfer Object. Ye wo data hai jo user naya task banate waqt bhejta hai.
/// Entity (TaskItem) seedha expose nahi karte, taake user Id ya CreatedAt jaisi cheezein na bhej sake.
/// [Required], [StringLength] = validation rules. Galat data par API khud 400 Bad Request deta hai.
/// </summary>
public class CreateTaskDto
{
    [Required(ErrorMessage = "Title zaroori hai.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Title 3 se 200 characters ka hona chahiye.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Description 2000 characters se zyada nahi ho sakti.")]
    public string? Description { get; set; }

    [EnumDataType(typeof(TaskItemStatus), ErrorMessage = "Status must be Pending, InProgress or Completed.")]
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

    [EnumDataType(typeof(TaskPriority), ErrorMessage = "Priority must be Low, Medium or High.")]
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime? DueDate { get; set; }

    public int? CategoryId { get; set; }

    public int? AssignedToUserId { get; set; }
}
