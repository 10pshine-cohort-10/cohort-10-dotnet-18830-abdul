using TaskManagement.Core.Common;
using TaskManagement.Core.DTOs.Users;

namespace TaskManagement.Core.Interfaces;

/// <summary>User Profile aur users ki list (Admin ke liye).</summary>
public interface IUserService
{
    Task<ServiceResult<UserDto>> GetByIdAsync(int id);
    Task<List<UserDto>> GetAllAsync();
}
