using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

/// <summary>Categories table ka data access.</summary>
public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
}
