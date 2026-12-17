using TaskManagement.Core.Common;
using TaskManagement.Core.DTOs.Users;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Mappings;

namespace TaskManagement.Core.Services;

/// <summary>User Profile aur users ki list.</summary>
public class UserService : IUserService
{
    private readonly IUserRepository _users;

    public UserService(IUserRepository users)
    {
        ArgumentNullException.ThrowIfNull(users);
        _users = users;
    }

    public async Task<ServiceResult<UserDto>> GetByIdAsync(int id)
    {
        var user = await _users.GetByIdAsync(id);
        return user is null
            ? ServiceResult<UserDto>.NotFound($"User with id {id} not found.")
            : ServiceResult<UserDto>.Success(user.ToDto());
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await _users.GetAllAsync();
        return users.Select(u => u.ToDto()).ToList();
    }
}
