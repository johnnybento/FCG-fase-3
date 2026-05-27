using System.Text.RegularExpressions;
using FGC.UsersAPI.Domain.Exceptions;

namespace FGC.UsersAPI.Domain.ValueObjects;

public static class StrongPassword
{
    public static void EnsureValid(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new DomainException("Password cannot be empty.");

        if (password.Length < 8)
            throw new DomainException("Password must be at least 8 characters.");

        if (!Regex.IsMatch(password, @"[A-Za-z]"))
            throw new DomainException("Password must contain at least one letter.");

        if (!Regex.IsMatch(password, @"\d"))
            throw new DomainException("Password must contain at least one number.");

        if (!Regex.IsMatch(password, @"[!@#$%^&*(),.?""':{}|<>_\-\\/\[\];]"))
            throw new DomainException("Password must contain at least one special character.");
    }
}
