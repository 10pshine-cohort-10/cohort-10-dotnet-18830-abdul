using TaskManagement.Core.Common;
using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

/// <summary>Login ke baad JWT token banana. Asal code API project ke Security folder mein hai.</summary>
public interface ITokenService
{
    AuthToken CreateToken(User user);
}
