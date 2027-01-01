using Moq;
using TaskManagement.Core.Common;
using TaskManagement.Core.DTOs.Tasks;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Services;
using TaskManagement.Tests.Helpers;

namespace TaskManagement.Tests.Services;

/// <summary>
/// TaskService ke unit tests. Asli database ke bajaye Moq se "fake" repository lagate hain,
/// taake sirf business rules test hon. Har test 3 hisson mein: Arrange (tayyari), Act (chalana), Assert (check).
/// </summary>
public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repository = new();
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _repository.Setup(r => r.CategoryExistsAsync(It.IsAny<int>())).ReturnsAsync(true);
        _repository.Setup(r => r.UserExistsAsync(It.IsAny<int>())).ReturnsAsync(true);
        _service = new TaskService(_repository.Object);
    }

    private static CreateTaskDto ValidCreateDto(int? assignedTo = null) => new()
    {
        Title = "New task",
        Priority = TaskPriority.High,
        DueDate = DateTime.UtcNow.AddDays(3),
        CategoryId = 1,
        AssignedToUserId = assignedTo
    };

    [Fact]
    public async Task GetById_WhenTaskDoesNotExist_ReturnsNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((TaskItem?)null);

        var result = await _service.GetByIdAsync(99, TestData.Admin);

        Assert.False(result.IsSuccess);
        Assert.Equal(ServiceErrorType.NotFound, result.ErrorType);
    }

    [Fact]
    public async Task GetById_WhenUserIsNotInvolved_ReturnsForbidden()
    {
        _repository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(TestData.Task(10, createdBy: 1, assignedTo: 2));

        var result = await _service.GetByIdAsync(10, TestData.OtherUser);

        Assert.Equal(ServiceErrorType.Forbidden, result.ErrorType);
    }

    [Fact]
    public async Task GetById_WhenUserIsAssigned_ReturnsTaskWithCategoryName()
    {
        _repository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(TestData.Task(10, createdBy: 1, assignedTo: 2));

        var result = await _service.GetByIdAsync(10, TestData.RegularUser);

        Assert.True(result.IsSuccess);
        Assert.Equal(10, result.Data!.Id);
        Assert.Equal("Work", result.Data.CategoryName);
    }

    [Fact]
    public async Task GetAll_ForAdmin_RequestsAllTasks()
    {
        _repository.Setup(r => r.GetAllAsync(It.IsAny<TaskFilterDto>(), null)).ReturnsAsync(new List<TaskItem> { TestData.Task(1), TestData.Task(2) });

        var tasks = await _service.GetAllAsync(new TaskFilterDto(), TestData.Admin);

        Assert.Equal(2, tasks.Count);
        _repository.Verify(r => r.GetAllAsync(It.IsAny<TaskFilterDto>(), null), Times.Once);
    }

    [Fact]
    public async Task GetAll_ForRegularUser_RequestsOnlyOwnTasks()
    {
        _repository.Setup(r => r.GetAllAsync(It.IsAny<TaskFilterDto>(), 2)).ReturnsAsync(new List<TaskItem> { TestData.Task(1) });

        await _service.GetAllAsync(new TaskFilterDto(), TestData.RegularUser);

        _repository.Verify(r => r.GetAllAsync(It.IsAny<TaskFilterDto>(), 2), Times.Once);
    }

    [Fact]
    public async Task Create_WithPastDueDate_ReturnsValidationError()
    {
        var dto = ValidCreateDto();
        dto.DueDate = DateTime.UtcNow.AddDays(-2);

        var result = await _service.CreateAsync(dto, TestData.Admin);

        Assert.Equal(ServiceErrorType.Validation, result.ErrorType);
        _repository.Verify(r => r.AddAsync(It.IsAny<TaskItem>()), Times.Never);
    }

    [Fact]
    public async Task Create_WithUnknownCategory_ReturnsValidationError()
    {
        _repository.Setup(r => r.CategoryExistsAsync(999)).ReturnsAsync(false);
        var dto = ValidCreateDto();
        dto.CategoryId = 999;

        var result = await _service.CreateAsync(dto, TestData.Admin);

        Assert.Equal(ServiceErrorType.Validation, result.ErrorType);
        Assert.Contains("Category", result.ErrorMessage);
    }

    [Fact]
    public async Task Create_ByRegularUserAssigningSomeoneElse_ReturnsForbidden()
    {
        var result = await _service.CreateAsync(ValidCreateDto(assignedTo: 5), TestData.RegularUser);

        Assert.Equal(ServiceErrorType.Forbidden, result.ErrorType);
    }

    [Fact]
    public async Task Create_ByRegularUserWithoutAssignee_AssignsTaskToSelf()
    {
        TaskItem? saved = null;
        _repository.Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
            .Callback<TaskItem>(t => { t.Id = 50; saved = t; })
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(ValidCreateDto(), TestData.RegularUser);

        Assert.True(result.IsSuccess);
        Assert.NotNull(saved);
        Assert.Equal(TestData.RegularUser.UserId, saved!.AssignedToUserId);
        Assert.Equal(TestData.RegularUser.UserId, saved.CreatedByUserId);
    }

    [Fact]
    public async Task Create_ByAdmin_CanAssignAnyUser()
    {
        _repository.Setup(r => r.AddAsync(It.IsAny<TaskItem>())).Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(ValidCreateDto(assignedTo: 5), TestData.Admin);

        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Data!.AssignedToUserId);
        _repository.Verify(r => r.AddAsync(It.Is<TaskItem>(t => t.Title == "New task")), Times.Once);
    }

    [Fact]
    public async Task Update_WhenTaskDoesNotExist_ReturnsNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((TaskItem?)null);

        var result = await _service.UpdateAsync(99, new UpdateTaskDto { Title = "x y z" }, TestData.Admin);

        Assert.Equal(ServiceErrorType.NotFound, result.ErrorType);
    }

    [Fact]
    public async Task Update_ByAssignedUser_ChangesStatus()
    {
        var task = TestData.Task(10, createdBy: 1, assignedTo: 2);
        _repository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(task);
        var dto = new UpdateTaskDto { Title = "Updated title", Status = TaskItemStatus.Completed, Priority = TaskPriority.Low, CategoryId = 1 };

        var result = await _service.UpdateAsync(10, dto, TestData.RegularUser);

        Assert.True(result.IsSuccess);
        Assert.Equal(TaskItemStatus.Completed, task.Status);
        Assert.NotNull(task.UpdatedAt);
        _repository.Verify(r => r.UpdateAsync(task), Times.Once);
    }

    [Fact]
    public async Task Update_ByRegularUserKeepingAdminChosenAssignee_KeepsAssignee()
    {
        // User 2 ne task banaya, Admin ne user 5 ko assign kiya. User 2 edit kare to assignee 5 hi rahe.
        var task = TestData.Task(10, createdBy: 2, assignedTo: 5);
        _repository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(task);
        var dto = new UpdateTaskDto { Title = "Edited by creator", Status = TaskItemStatus.InProgress, AssignedToUserId = 5 };

        var result = await _service.UpdateAsync(10, dto, TestData.RegularUser);

        Assert.True(result.IsSuccess);
        Assert.Equal(5, task.AssignedToUserId);
    }

    [Fact]
    public async Task Update_ByRegularUserAssigningNewOtherUser_ReturnsForbidden()
    {
        var task = TestData.Task(10, createdBy: 2, assignedTo: 2);
        _repository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(task);
        var dto = new UpdateTaskDto { Title = "Reassign attempt", AssignedToUserId = 5 };

        var result = await _service.UpdateAsync(10, dto, TestData.RegularUser);

        Assert.Equal(ServiceErrorType.Forbidden, result.ErrorType);
        _repository.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>()), Times.Never);
    }

    [Fact]
    public async Task UpdateStatus_ByCreator_UsesStatusOnlyRepositoryWrite()
    {
        // User 2 ne task banaya, Admin ne user 5 ko assign kiya. Status badalne se assignee na badle.
        var task = TestData.Task(10, createdBy: 2, assignedTo: 5);
        _repository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(task);
        // Mock bhi asal repository ki tarah status likhta hai, taake lautaya gaya DTO check ho sake
        _repository.Setup(r => r.UpdateStatusAsync(10, TaskItemStatus.Completed, It.IsAny<DateTime>()))
            .Callback<int, TaskItemStatus, DateTime>((_, status, updatedAt) =>
            {
                task.Status = status;
                task.UpdatedAt = updatedAt;
            })
            .ReturnsAsync(true);

        var result = await _service.UpdateStatusAsync(10, TaskItemStatus.Completed, TestData.RegularUser);

        Assert.True(result.IsSuccess);
        Assert.Equal(TaskItemStatus.Completed, result.Data!.Status);
        Assert.Equal(5, result.Data.AssignedToUserId);
        Assert.Equal(5, task.AssignedToUserId);
        _repository.Verify(r => r.UpdateStatusAsync(10, TaskItemStatus.Completed, It.IsAny<DateTime>()), Times.Once);
        _repository.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>()), Times.Never); // poori row kabhi nahi likhi
    }

    [Fact]
    public async Task UpdateStatus_ByUninvolvedUser_ReturnsForbidden()
    {
        _repository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(TestData.Task(10, createdBy: 1, assignedTo: 2));

        var result = await _service.UpdateStatusAsync(10, TaskItemStatus.Completed, TestData.OtherUser);

        Assert.Equal(ServiceErrorType.Forbidden, result.ErrorType);
        _repository.Verify(r => r.UpdateStatusAsync(It.IsAny<int>(), It.IsAny<TaskItemStatus>(), It.IsAny<DateTime>()), Times.Never);
    }

    [Fact]
    public async Task UpdateStatus_WhenTaskDoesNotExist_ReturnsNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((TaskItem?)null);

        var result = await _service.UpdateStatusAsync(99, TaskItemStatus.Completed, TestData.Admin);

        Assert.Equal(ServiceErrorType.NotFound, result.ErrorType);
    }

    [Fact]
    public async Task Delete_ByUserWhoDidNotCreateTask_ReturnsForbidden()
    {
        _repository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(TestData.Task(10, createdBy: 1, assignedTo: 2));

        var result = await _service.DeleteAsync(10, TestData.RegularUser);

        Assert.Equal(ServiceErrorType.Forbidden, result.ErrorType);
        _repository.Verify(r => r.DeleteAsync(It.IsAny<TaskItem>()), Times.Never);
    }

    [Fact]
    public async Task Delete_ByAdmin_DeletesTask()
    {
        var task = TestData.Task(10, createdBy: 2);
        _repository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(task);

        var result = await _service.DeleteAsync(10, TestData.Admin);

        Assert.True(result.IsSuccess);
        _repository.Verify(r => r.DeleteAsync(task), Times.Once);
    }

    [Fact]
    public async Task GetSummary_ForAdmin_ReturnsAllCountsWithScopeAllTasks()
    {
        _repository.Setup(r => r.GetDashboardCountsAsync(null, It.IsAny<DateTime>()))
            .ReturnsAsync(new TaskCounts(Total: 7, Pending: 4, InProgress: 2, Completed: 1, Overdue: 3));

        var summary = await _service.GetSummaryAsync(TestData.Admin);

        Assert.Equal("AllTasks", summary.Scope);
        Assert.Equal(7, summary.TotalTasks);
        Assert.Equal(4, summary.PendingCount);
        Assert.Equal(2, summary.InProgressCount);
        Assert.Equal(1, summary.CompletedCount);
        Assert.Equal(3, summary.OverdueCount);
    }

    [Fact]
    public async Task GetSummary_ForRegularUser_UsesOwnTasksWithScopeMyTasks()
    {
        _repository.Setup(r => r.GetDashboardCountsAsync(2, It.IsAny<DateTime>()))
            .ReturnsAsync(new TaskCounts(Total: 1, Pending: 1, InProgress: 0, Completed: 0, Overdue: 0));

        var summary = await _service.GetSummaryAsync(TestData.RegularUser);

        Assert.Equal("MyTasks", summary.Scope);
        Assert.Equal(1, summary.TotalTasks);
        Assert.Equal(0, summary.CompletedCount);
    }
}
