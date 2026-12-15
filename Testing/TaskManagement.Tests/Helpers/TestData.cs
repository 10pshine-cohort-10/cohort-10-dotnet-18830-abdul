using TaskManagement.Core.Common;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;

namespace TaskManagement.Tests.Helpers;

/// <summary>Tests mein baar baar use hone wala sample data.</summary>
public static class TestData
{
    public static readonly CurrentUser Admin = new(1, UserRole.Admin);
    public static readonly CurrentUser RegularUser = new(2, UserRole.User);
    public static readonly CurrentUser OtherUser = new(3, UserRole.User);

    public static TaskItem Task(int id = 10, int createdBy = 2, int? assignedTo = 2,
        TaskItemStatus status = TaskItemStatus.Pending) => new()
    {
        Id = id,
        Title = $"Task {id}",
        Description = "Sample description",
        Status = status,
        Priority = TaskPriority.Medium,
        CreatedByUserId = createdBy,
        AssignedToUserId = assignedTo,
        CategoryId = 1,
        Category = new Category { Id = 1, Name = "Work" },
        CreatedAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc)
    };

    public static User User(int id = 2, string email = "user@test.com", UserRole role = UserRole.User) => new()
    {
        Id = id,
        FullName = "Test User",
        Email = email,
        PasswordHash = "hashed-password",
        Role = role,
        CreatedAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc)
    };
}
