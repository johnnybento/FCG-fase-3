using FGC.UsersAPI.Domain.Entities;

namespace FGC.UsersAPI.Application.Abstractions;

public interface IJwtService
{
    string GenerateToken(User user);
}
