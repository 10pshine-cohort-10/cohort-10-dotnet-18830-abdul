using System.ComponentModel.DataAnnotations;
using TaskManagement.Core.Enums;

namespace TaskManagement.Core.DTOs.Tasks;

/// <summary>
/// Sirf status badalne ke liye (PATCH /api/tasks/5/status).
/// Baqi fields (title, assignee, due date...) server par jaisi hain waisi rehti hain,
/// is liye browser ka purana snapshot kisi aur ki tabdeeli ko overwrite nahi karta.
/// </summary>
public class UpdateTaskStatusDto
{
    [Required(ErrorMessage = "Status is required.")]
    [EnumDataType(typeof(TaskItemStatus), ErrorMessage = "Status must be Pending, InProgress or Completed.")]
    public TaskItemStatus? Status { get; set; }
}
