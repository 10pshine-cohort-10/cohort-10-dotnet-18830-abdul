using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.DTOs.Tasks;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Tests.Repositories;

/// <summary>
/// Data access layer ke tests. SQL Server ke bajaye EF Core ka "InMemory" database use karte hain:
/// har test ka apna naya, khaali database (memory mein), jo test ke baad khatam ho jata hai.
/// </summary>
public class TaskRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly TaskRepository _repository;
    private readonly DbContextOptions<AppDbContext> _options;

    public TaskRepositoryTests()
    {
        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"TasksDb_{Guid.NewGuid()}")
            .Options;

        _context = new AppDbContext(_options);
        _repository = new TaskRepository(_context);
        SeedTestData();
    }

    private void SeedTestData()
    {
        _context.Users.AddRange(
            new User { Id = 1, FullName = "Admin", Email = "admin@test.com", PasswordHash = "h", Role = UserRole.Admin },
            new User { Id = 2, FullName = "Ali", Email = "ali@test.com", PasswordHash = "h" },
            new User { Id = 3, FullName = "Sara", Email = "sara@test.com", PasswordHash = "h" });

        _context.Categories.AddRange(
            new Category { Id = 1, Name = "Work" },
            new Category { Id = 2, Name = "Study" });

        var now = DateTime.UtcNow;
        _context.Tasks.AddRange(
            new TaskItem { Id = 1, Title = "Write API", Status = TaskItemStatus.Pending, Priority = TaskPriority.High, CategoryId = 1, AssignedToUserId = 2, CreatedByUserId = 1, DueDate = now.AddDays(-1) },
            new TaskItem { Id = 2, Title = "Learn React", Description = "hooks and state", Status = TaskItemStatus.InProgress, Priority = TaskPriority.Medium, CategoryId = 2, AssignedToUserId = 2, CreatedByUserId = 2 },
            new TaskItem { Id = 3, Title = "Review code", Status = TaskItemStatus.Completed, Priority = TaskPriority.Low, CategoryId = 1, AssignedToUserId = 3, CreatedByUserId = 1, DueDate = now.AddDays(-5) },
            new TaskItem { Id = 4, Title = "Plan sprint", Status = TaskItemStatus.Pending, Priority = TaskPriority.High, CategoryId = 1, AssignedToUserId = 3, CreatedByUserId = 3 });

        _context.SaveChanges();
        _context.ChangeTracker.Clear(); // tests ko fresh data database se padhna chahiye
    }

    [Fact]
    public async Task UpdateStatus_WritesOnlyStatusAndKeepsConcurrentChanges()
    {
        // Request A task load karta hai (jaise service access check ke liye karti hai)
        var loaded = await _repository.GetByIdAsync(1);
        Assert.NotNull(loaded);

        // Beech mein doosri request (alag DbContext) title aur assignee badal deti hai
        await using (var other = new AppDbContext(_options))
        {
            var task = await other.Tasks.FirstAsync(t => t.Id == 1);
            task.Title = "Changed by someone else";
            task.AssignedToUserId = 3;
            await other.SaveChangesAsync();
        }

        // Ab request A sirf status badalti hai
        var updatedAt = DateTime.UtcNow;
        var saved = await _repository.UpdateStatusAsync(1, TaskItemStatus.Completed, updatedAt);

        Assert.True(saved);
        await using var check = new AppDbContext(_options);
        var row = await check.Tasks.AsNoTracking().FirstAsync(t => t.Id == 1);
        Assert.Equal(TaskItemStatus.Completed, row.Status);
        Assert.Equal(updatedAt, row.UpdatedAt);
        Assert.Equal("Changed by someone else", row.Title); // purani qeemat ne overwrite nahi kiya
        Assert.Equal(3, row.AssignedToUserId);
    }

    [Fact]
    public async Task UpdateStatus_WhenTaskIsDeletedAfterLoading_ReturnsFalse()
    {
        // Service ne task load kiya (is context mein tracked)...
        var loaded = await _repository.GetByIdAsync(1);
        Assert.NotNull(loaded);

        // ...phir doosri request ne use delete kar diya
        await using (var other = new AppDbContext(_options))
        {
            other.Tasks.Remove(await other.Tasks.FirstAsync(t => t.Id == 1));
            await other.SaveChangesAsync();
        }

        var saved = await _repository.UpdateStatusAsync(1, TaskItemStatus.Completed, DateTime.UtcNow);

        Assert.False(saved); // 500 error nahi, balke "nahi mila" (service 404 deti hai)
    }

    [Fact]
    public async Task UpdateStatus_WhenTaskDoesNotExist_ReturnsFalse()
    {
        var saved = await _repository.UpdateStatusAsync(999, TaskItemStatus.Completed, DateTime.UtcNow);

        Assert.False(saved);
    }

    [Fact]
    public async Task GetAll_WithoutFilters_ForAdmin_ReturnsAllTasks()
    {
        var tasks = await _repository.GetAllAsync(new TaskFilterDto(), visibleToUserId: null);

        Assert.Equal(4, tasks.Count);
    }

    [Fact]
    public async Task GetAll_ForRegularUser_ReturnsOnlyAssignedOrCreatedTasks()
    {
        var tasks = await _repository.GetAllAsync(new TaskFilterDto(), visibleToUserId: 2);

        Assert.Equal(2, tasks.Count);
        Assert.All(tasks, t => Assert.True(t.AssignedToUserId == 2 || t.CreatedByUserId == 2));
    }

    [Fact]
    public async Task GetAll_WithStatusFilter_ReturnsMatchingTasks()
    {
        var tasks = await _repository.GetAllAsync(new TaskFilterDto { Status = TaskItemStatus.Pending }, null);

        Assert.Equal(2, tasks.Count);
        Assert.All(tasks, t => Assert.Equal(TaskItemStatus.Pending, t.Status));
    }

    [Fact]
    public async Task GetAll_WithSearch_MatchesTitleOrDescription()
    {
        var tasks = await _repository.GetAllAsync(new TaskFilterDto { Search = "hooks" }, null);

        var task = Assert.Single(tasks);
        Assert.Equal("Learn React", task.Title);
    }

    [Fact]
    public async Task GetById_IncludesRelatedCategoryAndUsers()
    {
        var task = await _repository.GetByIdAsync(1);

        Assert.NotNull(task);
        Assert.Equal("Work", task!.Category?.Name);
        Assert.Equal("Ali", task.AssignedToUser?.FullName);
        Assert.Equal("Admin", task.CreatedByUser?.FullName);
    }

    [Fact]
    public async Task Add_SavesTaskAndGeneratesId()
    {
        var task = new TaskItem { Title = "New one", CreatedByUserId = 1, CategoryId = 2 };

        await _repository.AddAsync(task);

        Assert.True(task.Id > 0);
        Assert.Equal(5, await _context.Tasks.CountAsync());
    }

    [Fact]
    public async Task Delete_RemovesTask()
    {
        var task = await _repository.GetByIdAsync(4);

        await _repository.DeleteAsync(task!);

        Assert.Null(await _repository.GetByIdAsync(4));
    }

    [Fact]
    public async Task GetDashboardCounts_ForAdmin_CountsAllTasksByStatus()
    {
        var counts = await _repository.GetDashboardCountsAsync(null, DateTime.UtcNow);

        Assert.Equal(4, counts.Total);
        Assert.Equal(2, counts.Pending);
        Assert.Equal(1, counts.InProgress);
        Assert.Equal(1, counts.Completed);
    }

    [Fact]
    public async Task GetDashboardCounts_OverdueIgnoresCompletedTasks()
    {
        // Task 1 overdue + Pending (count hoga), Task 3 overdue lekin Completed (nahi hoga)
        var counts = await _repository.GetDashboardCountsAsync(null, DateTime.UtcNow);

        Assert.Equal(1, counts.Overdue);
    }

    [Fact]
    public async Task CategoryExists_ReturnsCorrectValue()
    {
        Assert.True(await _repository.CategoryExistsAsync(1));
        Assert.False(await _repository.CategoryExistsAsync(99));
    }

    public void Dispose() => _context.Dispose();
}
