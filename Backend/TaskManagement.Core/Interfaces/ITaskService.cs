using TaskManagement.Core.Common;
using TaskManagement.Core.DTOs.Dashboard;
using TaskManagement.Core.DTOs.Tasks;
using TaskManagement.Core.Enums;

namespace TaskManagement.Core.Interfaces;

/// <summary>
/// Tasks ki business logic. Har method ko CurrentUser milta hai taake role-based rules lag saken:
/// Admin sab kuch dekh/badal sakta hai, regular user sirf apne tasks.
/// </summary>
public interface ITaskService
{
    Task<List<TaskResponseDto>> GetAllAsync(TaskFilterDto filter, CurrentUser currentUser);
    Task<ServiceResult<TaskResponseDto>> GetByIdAsync(int id, CurrentUser currentUser);
    Task<ServiceResult<TaskResponseDto>> CreateAsync(CreateTaskDto dto, CurrentUser currentUser);
    Task<ServiceResult<TaskResponseDto>> UpdateAsync(int id, UpdateTaskDto dto, CurrentUser currentUser);
    Task<ServiceResult<TaskResponseDto>> UpdateStatusAsync(int id, TaskItemStatus status, CurrentUser currentUser);
    Task<ServiceResult<bool>> DeleteAsync(int id, CurrentUser currentUser);
    Task<DashboardSummaryDto> GetSummaryAsync(CurrentUser currentUser);
}
