using Cbt.Application.Security;
using Cbt.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Cbt.Infrastructure.Security;

public sealed class PinHasher : IPinHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(User user, string pin) => _hasher.HashPassword(user, pin);

    public bool Verify(User user, string? hash, string pin)
    {
        if (string.IsNullOrEmpty(hash)) return false;
        return _hasher.VerifyHashedPassword(user, hash, pin) != PasswordVerificationResult.Failed;
    }
}
