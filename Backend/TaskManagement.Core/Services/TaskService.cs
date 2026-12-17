using TaskManagement.Core.Common;
using TaskManagement.Core.DTOs.Dashboard;
using TaskManagement.Core.DTOs.Tasks;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Mappings;

namespace TaskManagement.Core.Services;

/// <summary>
/// Tasks ki saari business logic aur role-based rules:
/// - Admin: saare tasks dekh, bana, badal aur delete kar sakta hai, kisi ko bhi assign kar sakta hai.
/// - User: sirf wo tasks jo usay assign hain ya usne banaye; sirf khud ko assign kar sakta hai;
///   sirf apne banaye hue tasks delete kar sakta hai.
/// Ye class database ke baare mein kuch nahi jaanti (sirf ITaskRepository), is liye xUnit se aasani se test hoti hai.
/// </summary>
public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public async Task<List<TaskResponseDto>> GetAllAsync(TaskFilterDto filter, CurrentUser currentUser)
    {
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(currentUser);

        var tasks = await _repository.GetAllAsync(filter, VisibleTo(currentUser));
        return tasks.Select(t => t.ToDto()).ToList();
    }

    public async Task<ServiceResult<TaskResponseDto>> GetByIdAsync(int id, CurrentUser currentUser)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        var task = await _repository.GetByIdAsync(id);
        if (task is null)
        {
            return ServiceResult<TaskResponseDto>.NotFound($"Task with id {id} not found.");
        }

        if (!CanAccess(task, currentUser))
        {
            return ServiceResult<TaskResponseDto>.Forbidden("You do not have access to this task.");
        }

        return ServiceResult<TaskResponseDto>.Success(task.ToDto());
    }

    public async Task<ServiceResult<TaskResponseDto>> CreateAsync(CreateTaskDto dto, CurrentUser currentUser)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentException.ThrowIfNullOrWhiteSpace(dto.Title);

        if (dto.DueDate.HasValue && dto.DueDate.Value.Date < DateTime.UtcNow.Date)
        {
            return ServiceResult<TaskResponseDto>.Invalid("Due date cannot be in the past.");
        }

        // Regular user sirf khud ko assign kar sakta hai; khaali chhoda to khud ko assign ho jata hai
        var assignedTo = dto.AssignedToUserId;
        if (!currentUser.IsAdmin)
        {
            if (assignedTo.HasValue && assignedTo.Value != currentUser.UserId)
            {
                return ServiceResult<TaskResponseDto>.Forbidden("Only admins can assign tasks to other users.");
            }

            assignedTo = currentUser.UserId;
        }

        var relationError = await ValidateRelationsAsync(dto.CategoryId, assignedTo);
        if (relationError is not null)
        {
            return ServiceResult<TaskResponseDto>.Invalid(relationError);
        }

        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            Status = dto.Status,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            CategoryId = dto.CategoryId,
            AssignedToUserId = assignedTo,
            CreatedByUserId = currentUser.UserId,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(task);

        // Dobara load karte hain taake CategoryName aur user names bhi response mein aa jayen
        var saved = await _repository.GetByIdAsync(task.Id);
        return ServiceResult<TaskResponseDto>.Success((saved ?? task).ToDto());
    }

    public async Task<ServiceResult<TaskResponseDto>> UpdateAsync(int id, UpdateTaskDto dto, CurrentUser currentUser)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentException.ThrowIfNullOrWhiteSpace(dto.Title);

        var task = await _repository.GetByIdAsync(id);
        if (task is null)
        {
            return ServiceResult<TaskResponseDto>.NotFound($"Task with id {id} not found.");
        }

        if (!CanAccess(task, currentUser))
        {
            return ServiceResult<TaskResponseDto>.Forbidden("You do not have access to this task.");
        }

        var assignedTo = dto.AssignedToUserId;
        if (!currentUser.IsAdmin)
        {
            if (assignedTo.HasValue && assignedTo.Value != currentUser.UserId)
            {
                return ServiceResult<TaskResponseDto>.Forbidden("Only admins can assign tasks to other users.");
            }

            assignedTo = currentUser.UserId;
        }

        var relationError = await ValidateRelationsAsync(dto.CategoryId, assignedTo);
        if (relationError is not null)
        {
            return ServiceResult<TaskResponseDto>.Invalid(relationError);
        }

        task.Title = dto.Title.Trim();
        task.Description = dto.Description?.Trim();
        task.Status = dto.Status;
        task.Priority = dto.Priority;
        task.DueDate = dto.DueDate;
        task.CategoryId = dto.CategoryId;
        task.AssignedToUserId = assignedTo;
        task.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(task);

        var updated = await _repository.GetByIdAsync(id);
        return ServiceResult<TaskResponseDto>.Success((updated ?? task).ToDto());
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id, CurrentUser currentUser)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        var task = await _repository.GetByIdAsync(id);
        if (task is null)
        {
            return ServiceResult<bool>.NotFound($"Task with id {id} not found.");
        }

        // Delete sirf Admin ya task banane wala kar sakta hai
        if (!currentUser.IsAdmin && task.CreatedByUserId != currentUser.UserId)
        {
            return ServiceResult<bool>.Forbidden("Only the task creator or an admin can delete this task.");
        }

        await _repository.DeleteAsync(task);
        return ServiceResult<bool>.Success(true);
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(CurrentUser currentUser)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        var visibleTo = VisibleTo(currentUser);
        var counts = await _repository.GetStatusCountsAsync(visibleTo);
        var overdue = await _repository.GetOverdueCountAsync(visibleTo, DateTime.UtcNow);

        int CountOf(TaskItemStatus status) => counts.TryGetValue(status, out var value) ? value : 0;

        return new DashboardSummaryDto
        {
            Scope = currentUser.IsAdmin ? "AllTasks" : "MyTasks",
            PendingCount = CountOf(TaskItemStatus.Pending),
            InProgressCount = CountOf(TaskItemStatus.InProgress),
            CompletedCount = CountOf(TaskItemStatus.Completed),
            TotalTasks = counts.Values.Sum(),
            OverdueCount = overdue
        };
    }

    /// <summary>Admin ke liye null (sab tasks), warna user ki Id.</summary>
    private static int? VisibleTo(CurrentUser user) => user.IsAdmin ? null : user.UserId;

    private static bool CanAccess(TaskItem task, CurrentUser user) =>
        user.IsAdmin || task.AssignedToUserId == user.UserId || task.CreatedByUserId == user.UserId;

    /// <summary>Check karta hai ke di gayi category aur user database mein mojood hain.</summary>
    private async Task<string?> ValidateRelationsAsync(int? categoryId, int? assignedToUserId)
    {
        if (categoryId.HasValue && !await _repository.CategoryExistsAsync(categoryId.Value))
        {
            return $"Category with id {categoryId} does not exist.";
        }

        if (assignedToUserId.HasValue && !await _repository.UserExistsAsync(assignedToUserId.Value))
        {
            return $"User with id {assignedToUserId} does not exist.";
        }

        return null;
    }
}
