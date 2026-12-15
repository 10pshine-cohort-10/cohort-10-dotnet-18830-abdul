using TaskManagement.Core.Enums;

namespace TaskManagement.Core.DTOs.Tasks;

/// <summary>
/// Task List screen ke filters. URL mein aate hain, jaise:
/// GET /api/tasks?status=Pending&amp;priority=High&amp;search=react
/// Sab optional hain. Kuch na bhejo to saare tasks aate hain.
/// </summary>
public class TaskFilterDto
{
    public TaskItemStatus? Status { get; set; }
    public TaskPriority? Priority { get; set; }
    public int? CategoryId { get; set; }
    public int? AssignedToUserId { get; set; }
    public string? Search { get; set; }
}
