using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

/// <summary>Users table ka data access.</summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task AddAsync(User user);
    Task<List<User>> GetAllAsync();
}
