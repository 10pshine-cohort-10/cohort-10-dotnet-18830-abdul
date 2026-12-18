namespace TaskManagement.Core.Entities;

/// <summary>
/// Database ki "Categories" table. Assignment: "Categorize tasks".
/// </summary>
public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
