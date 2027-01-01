using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Common;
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
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<List<TaskItem>> GetAllAsync(TaskFilterDto filter, int? visibleToUserId)
    {
        ArgumentNullException.ThrowIfNull(filter);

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
        ArgumentNullException.ThrowIfNull(task);
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(); // SaveChanges par hi asal INSERT chalta hai
    }

    public async Task UpdateAsync(TaskItem task)
    {
        ArgumentNullException.ThrowIfNull(task);
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Sirf do columns ka UPDATE: SET Status = ..., UpdatedAt = ... WHERE Id = ...
    /// Update(task) poori row likhta hai, jis se beech mein kisi aur ki tabdeeli (title, assignee)
    /// purani qeemat se mit sakti thi. Yahan EF Core ko bata dete hain ke sirf yehi do properties badli hain.
    /// </summary>
    public async Task<bool> UpdateStatusAsync(int id, TaskItemStatus status, DateTime updatedAtUtc)
    {
        // Agar is context mein task pehle se load hai (service ne access check ke liye load kiya), wahi entry use karo
        var tracked = _context.Tasks.Local.FirstOrDefault(t => t.Id == id);
        if (tracked is null && !await _context.Tasks.AnyAsync(t => t.Id == id))
        {
            return false;
        }

        var entry = tracked is not null
            ? _context.Entry(tracked)
            : _context.Tasks.Attach(new TaskItem { Id = id }); // sirf key wala "stub", baqi columns nahi likhe jayenge

        entry.Property(t => t.Status).CurrentValue = status;
        entry.Property(t => t.Status).IsModified = true;
        entry.Property(t => t.UpdatedAt).CurrentValue = updatedAtUtc;
        entry.Property(t => t.UpdatedAt).IsModified = true;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Load karne ke baad kisi aur request ne task delete kar diya: UPDATE ne koi row nahi badli.
            // Sirf isi soorat ko "nahi mila" (false) maante hain; koi aur database masla upar jata hai.
            entry.State = EntityState.Detached;
            if (!await _context.Tasks.AsNoTracking().AnyAsync(t => t.Id == id))
            {
                return false;
            }

            throw;
        }

        // Response mein database ki taaza qeematein aayen (agar beech mein kisi ne title waghera badla ho)
        await entry.ReloadAsync();
        return true;
    }

    public async Task DeleteAsync(TaskItem task)
    {
        ArgumentNullException.ThrowIfNull(task);
        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
    }

    public Task<bool> CategoryExistsAsync(int categoryId) =>
        _context.Categories.AnyAsync(c => c.Id == categoryId);

    public Task<bool> UserExistsAsync(int userId) =>
        _context.Users.AnyAsync(u => u.Id == userId);

    public async Task<TaskCounts> GetDashboardCountsAsync(int? visibleToUserId, DateTime nowUtc)
    {
        // EK hi SQL query (GROUP BY ek constant): saare counts ek hi snapshot se aate hain
        var counts = await ApplyVisibility(_context.Tasks.AsNoTracking(), visibleToUserId)
            .GroupBy(t => 1)
            .Select(g => new TaskCounts(
                g.Count(),
                g.Count(t => t.Status == TaskItemStatus.Pending),
                g.Count(t => t.Status == TaskItemStatus.InProgress),
                g.Count(t => t.Status == TaskItemStatus.Completed),
                g.Count(t => t.DueDate != null && t.DueDate < nowUtc && t.Status != TaskItemStatus.Completed)))
            .FirstOrDefaultAsync();

        return counts ?? TaskCounts.Empty; // koi task na ho to sab 0
    }

    /// <summary>Regular user ke liye sirf wo tasks jo usay assign hain ya usne banaye.</summary>
    private static IQueryable<TaskItem> ApplyVisibility(IQueryable<TaskItem> query, int? visibleToUserId) =>
        visibleToUserId.HasValue
            ? query.Where(t => t.AssignedToUserId == visibleToUserId.Value || t.CreatedByUserId == visibleToUserId.Value)
            : query;
}
