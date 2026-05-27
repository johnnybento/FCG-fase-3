using FGC.UsersAPI.Domain.Common;
using FGC.UsersAPI.Domain.Exceptions;
using FGC.UsersAPI.Domain.ValueObjects;

namespace FGC.UsersAPI.Domain.Entities;

public class User : EntityBase<Guid>
{
    public string Name { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private User()
    {
    }

    public static User Create(string name, Email email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Replace(" ", "", StringComparison.Ordinal).Length == 0)
            throw new DomainException("Name cannot be empty.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Invalid password hash.");

        return new User
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Email = email,
            PasswordHash = passwordHash,
            CreatedAt = DateTime.UtcNow
        };
    }
}
