using TaskManagement.Core.DTOs.Categories;
using TaskManagement.Core.DTOs.Tasks;
using TaskManagement.Core.DTOs.Users;
using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Mappings;

/// <summary>
/// Entity (database ki shakal) ko DTO (API ki shakal) mein badalne wale helper methods.
/// Ek jagah rakhne se har service mein same code dobara nahi likhna padta.
/// </summary>
public static class MappingExtensions
{
    public static TaskResponseDto ToDto(this TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status,
        Priority = task.Priority,
        DueDate = task.DueDate,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt,
        CategoryId = task.CategoryId,
        CategoryName = task.Category?.Name,
        AssignedToUserId = task.AssignedToUserId,
        AssignedToUserName = task.AssignedToUser?.FullName,
        CreatedByUserId = task.CreatedByUserId,
        CreatedByUserName = task.CreatedByUser?.FullName
    };

    public static UserDto ToDto(this User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role,
        CreatedAt = user.CreatedAt
    };

    public static CategoryDto ToDto(this Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Description = category.Description
    };
}
