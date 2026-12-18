using TaskManagement.Core.Common;
using TaskManagement.Core.DTOs.Tasks;
using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

/// <summary>
/// Repository = sirf database se data lana/rakhna. Business rules yahan nahi hote.
/// Interface Core mein hai, asal code (EF Core) Infrastructure mein.
/// Is se unit tests mein asli database ke bajaye "mock" repository laga sakte hain.
/// </summary>
public interface ITaskRepository
{
    /// <param name="visibleToUserId">Null = saare tasks (Admin). Value = sirf wo tasks jo is user ko assign hain ya isne banaye.</param>
    Task<List<TaskItem>> GetAllAsync(TaskFilterDto filter, int? visibleToUserId);
    Task<TaskItem?> GetByIdAsync(int id);
    Task AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(TaskItem task);
    Task<bool> CategoryExistsAsync(int categoryId);
    Task<bool> UserExistsAsync(int userId);
    /// <summary>Dashboard ke saare counts (total, har status, overdue) ek hi query mein.</summary>
    Task<TaskCounts> GetDashboardCountsAsync(int? visibleToUserId, DateTime nowUtc);
}
