using Cbt.Domain.Entities;

namespace Cbt.Application.Security;

public interface IPinHasher
{
    string Hash(User user, string pin);
    bool Verify(User user, string? hash, string pin);
}
