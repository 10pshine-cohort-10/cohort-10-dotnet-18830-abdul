namespace TaskManagement.Core.DTOs.Categories;

/// <summary>New Task form ke category dropdown ke liye.</summary>
public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
