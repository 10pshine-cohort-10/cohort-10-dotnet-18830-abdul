using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.DTOs.Tasks;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

/// <summary>
/// ITaskRepository ka asal code: EF Core ke zariye SQL Server se baat karta hai.
/// Har method ke peeche EF Core khud SQL query (SELECT, INSERT, UPDATE, DELETE) banata hai.
/// </summary>
public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskItem>> GetAllAsync(TaskFilterDto filter, int? visibleToUserId)
    {
        // Include = related tables bhi saath lao (SQL JOIN)
        IQueryable<TaskItem> query = _context.Tasks
            .AsNoTracking()
            .Include(t => t.Category)
            .Include(t => t.AssignedToUser)
            .Include(t => t.CreatedByUser);

        query = ApplyVisibility(query, visibleToUserId);

        // Sirf wahi filter lagao jo user ne bheja ho (SQL WHERE)
        if (filter.Status.HasValue)
            query = query.Where(t => t.Status == filter.Status.Value);

        if (filter.Priority.HasValue)
            query = query.Where(t => t.Priority == filter.Priority.Value);

        if (filter.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == filter.CategoryId.Value);

        if (filter.AssignedToUserId.HasValue)
            query = query.Where(t => t.AssignedToUserId == filter.AssignedToUserId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            query = query.Where(t => t.Title.Contains(search) ||
                                     (t.Description != null && t.Description.Contains(search)));
        }

        // Naye tasks pehle (SQL ORDER BY)
        return await query
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _context.Tasks
            .Include(t => t.Category)
            .Include(t => t.AssignedToUser)
            .Include(t => t.CreatedByUser)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task AddAsync(TaskItem task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(); // SaveChanges par hi asal INSERT chalta hai
    }

    public async Task UpdateAsync(TaskItem task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(TaskItem task)
    {
        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
    }

    public Task<bool> CategoryExistsAsync(int categoryId) =>
        _context.Categories.AnyAsync(c => c.Id == categoryId);

    public Task<bool> UserExistsAsync(int userId) =>
        _context.Users.AnyAsync(u => u.Id == userId);

    public async Task<Dictionary<TaskItemStatus, int>> GetStatusCountsAsync(int? visibleToUserId)
    {
        // SQL: SELECT Status, COUNT(*) FROM Tasks GROUP BY Status
        var rows = await ApplyVisibility(_context.Tasks.AsNoTracking(), visibleToUserId)
            .GroupBy(t => t.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        return rows.ToDictionary(r => r.Status, r => r.Count);
    }

    public Task<int> GetOverdueCountAsync(int? visibleToUserId, DateTime nowUtc) =>
        ApplyVisibility(_context.Tasks.AsNoTracking(), visibleToUserId)
            .CountAsync(t => t.DueDate != null && t.DueDate < nowUtc && t.Status != TaskItemStatus.Completed);

    /// <summary>Regular user ke liye sirf wo tasks jo usay assign hain ya usne banaye.</summary>
    private static IQueryable<TaskItem> ApplyVisibility(IQueryable<TaskItem> query, int? visibleToUserId) =>
        visibleToUserId.HasValue
            ? query.Where(t => t.AssignedToUserId == visibleToUserId.Value || t.CreatedByUserId == visibleToUserId.Value)
            : query;
}
