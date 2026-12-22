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
    private const int MinTitleLength = 3;
    private const int MaxTitleLength = 200;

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

        // Pehle spaces hatao, phir length check karo (" a " jaisa title pass na ho)
        var title = dto.Title.Trim();
        if (title.Length is < MinTitleLength or > MaxTitleLength)
        {
            return ServiceResult<TaskResponseDto>.Invalid($"Title must be {MinTitleLength} to {MaxTitleLength} characters (leading and trailing spaces are not counted).");
        }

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
            Title = title,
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

        // Pehle spaces hatao, phir length check karo (" a " jaisa title pass na ho)
        var title = dto.Title.Trim();
        if (title.Length is < MinTitleLength or > MaxTitleLength)
        {
            return ServiceResult<TaskResponseDto>.Invalid($"Title must be {MinTitleLength} to {MaxTitleLength} characters (leading and trailing spaces are not counted).");
        }

        var task = await _repository.GetByIdAsync(id);
        if (task is null)
        {
            return ServiceResult<TaskResponseDto>.NotFound($"Task with id {id} not found.");
        }

        if (!CanAccess(task, currentUser))
        {
            return ServiceResult<TaskResponseDto>.Forbidden("You do not have access to this task.");
        }

        // Nayi due date past mein nahi ho sakti. Agar date badli hi nahi (task pehle se overdue hai),
        // to update allowed hai, taake overdue task ka status (jaise Completed) badla ja sake.
        var dueDateChanged = dto.DueDate != task.DueDate;
        if (dueDateChanged && dto.DueDate.HasValue && dto.DueDate.Value.Date < DateTime.UtcNow.Date)
        {
            return ServiceResult<TaskResponseDto>.Invalid("Due date cannot be in the past.");
        }

        // Regular user: mojooda assignee wapas bhejna (koi tabdeeli nahi) allowed hai, taake Admin ka
        // assign kiya hua task edit karne se khud ba khud usi user ko assign na ho jaye.
        // Kisi aur ko naya assign karna sirf Admin kar sakta hai; khaali chhoda to khud ko assign.
        var assignedTo = dto.AssignedToUserId;
        if (!currentUser.IsAdmin)
        {
            var keepsCurrentAssignee = assignedTo.HasValue && assignedTo == task.AssignedToUserId;
            if (assignedTo.HasValue && assignedTo.Value != currentUser.UserId && !keepsCurrentAssignee)
            {
                return ServiceResult<TaskResponseDto>.Forbidden("Only admins can assign tasks to other users.");
            }

            assignedTo ??= currentUser.UserId;
        }

        var relationError = await ValidateRelationsAsync(dto.CategoryId, assignedTo);
        if (relationError is not null)
        {
            return ServiceResult<TaskResponseDto>.Invalid(relationError);
        }

        task.Title = title;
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

    /// <summary>
    /// Sirf status badalta hai. Title, assignee, due date waghera ko haath nahi lagata, is liye
    /// "Move to" button kisi aur ki tabdeeli ko overwrite nahi karta aur task kisi aur ko assign nahi hota.
    /// </summary>
    public async Task<ServiceResult<TaskResponseDto>> UpdateStatusAsync(int id, TaskItemStatus status, CurrentUser currentUser)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        if (!Enum.IsDefined(status))
        {
            return ServiceResult<TaskResponseDto>.Invalid("Status must be Pending, InProgress or Completed.");
        }

        var task = await _repository.GetByIdAsync(id);
        if (task is null)
        {
            return ServiceResult<TaskResponseDto>.NotFound($"Task with id {id} not found.");
        }

        if (!CanAccess(task, currentUser))
        {
            return ServiceResult<TaskResponseDto>.Forbidden("You do not have access to this task.");
        }

        // Repository sirf Status aur UpdatedAt columns likhta hai, baqi row ko nahi chhedta
        var saved = await _repository.UpdateStatusAsync(id, status, DateTime.UtcNow);
        if (!saved)
        {
            return ServiceResult<TaskResponseDto>.NotFound($"Task with id {id} not found.");
        }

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

        // Saare counts ek hi database query se (ek hi snapshot)
        var counts = await _repository.GetDashboardCountsAsync(VisibleTo(currentUser), DateTime.UtcNow);

        return new DashboardSummaryDto
        {
            Scope = currentUser.IsAdmin ? "AllTasks" : "MyTasks",
            TotalTasks = counts.Total,
            PendingCount = counts.Pending,
            InProgressCount = counts.InProgress,
            CompletedCount = counts.Completed,
            OverdueCount = counts.Overdue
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
