using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

/// <summary>Users table ka EF Core code.</summary>
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public Task<User?> GetByIdAsync(int id) =>
        _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

    public Task<User?> GetByEmailAsync(string email) =>
        _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> EmailExistsAsync(string email) =>
        _context.Users.AnyAsync(u => u.Email == email);

    public async Task AddAsync(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        _context.Users.Add(user);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsDuplicateEmail(ex))
        {
            // Do registrations ek hi waqt par: doosri ko unique email index ne roka.
            // Sirf isi khaas error ko DuplicateEmailException banate hain; baqi errors waise hi rehte hain.
            _context.Entry(user).State = EntityState.Detached;
            throw new DuplicateEmailException("An account with this email already exists.", ex);
        }
    }

    /// <summary>SQL Server error 2601/2627 = unique index/constraint toota, aur wo bhi Users.Email ka.</summary>
    private static bool IsDuplicateEmail(DbUpdateException ex) =>
        ex.InnerException is SqlException { Number: 2601 or 2627 } sqlEx &&
        sqlEx.Message.Contains("IX_Users_Email", StringComparison.OrdinalIgnoreCase);

    public Task<List<User>> GetAllAsync() =>
        _context.Users.AsNoTracking().OrderBy(u => u.FullName).ToListAsync();
}
