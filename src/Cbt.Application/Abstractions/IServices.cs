using Cbt.Domain.Entities;
using Cbt.Domain.Enums;

namespace Cbt.Application.Abstractions;

public interface ISessionTokenService
{
    (string PlainToken, string Hash) CreateToken();
    string HashToken(string plainToken);
}

public interface IPendingUserCleanupService
{
    Task CleanupExpiredPendingUsersAsync(CancellationToken cancellationToken = default);
    Task CleanupExpiredPendingUserByIcAsync(string icNumber, CancellationToken cancellationToken = default);
}

public interface IFlowResponseBuilder
{
    DTOs.FlowResponse Build(UserSession session, string plainToken, string? devOtpCode = null);
}

public sealed class SessionContext
{
    public required UserSession Session { get; init; }
    public required User User { get; init; }
    public required string PlainToken { get; init; }
}
