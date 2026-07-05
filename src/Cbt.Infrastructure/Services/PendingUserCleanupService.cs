using Cbt.Application.Abstractions;
using Cbt.Application.Options;
using Cbt.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Cbt.Infrastructure.Services;

public sealed class PendingUserCleanupService(
    IApplicationDbContext db,
    IOptions<AppSettings> options) : IPendingUserCleanupService
{
    public async Task CleanupExpiredPendingUsersAsync(CancellationToken cancellationToken = default)
    {
        var cutoff = DateTime.UtcNow.AddMinutes(-options.Value.OnboardingSessionMinutes);
        var expired = await db.Users
            .Where(u => u.UserStatus == UserStatus.Pending && u.UpdatedAt < cutoff)
            .ToListAsync(cancellationToken);

        foreach (var user in expired)
            await RemovePendingUserAsync(user, cancellationToken);
    }

    public async Task CleanupExpiredPendingUserByIcAsync(string icNumber, CancellationToken cancellationToken = default)
    {
        var cutoff = DateTime.UtcNow.AddMinutes(-options.Value.OnboardingSessionMinutes);
        var user = await db.Users
            .FirstOrDefaultAsync(u => u.IcNumber == icNumber && u.UserStatus == UserStatus.Pending, cancellationToken);

        if (user is not null && user.UpdatedAt < cutoff)
            await RemovePendingUserAsync(user, cancellationToken);
    }

    private async Task RemovePendingUserAsync(Domain.Entities.User user, CancellationToken cancellationToken)
    {
        var sessions = await db.UserSessions.Where(s => s.UserId == user.Id).ToListAsync(cancellationToken);
        foreach (var session in sessions)
        {
            var otps = await db.OtpChallenges.Where(o => o.SessionId == session.Id).ToListAsync(cancellationToken);
            foreach (var otp in otps) db.Remove(otp);
            db.Remove(session);
        }

        var acceptances = await db.UserLegalAcceptances.Where(a => a.UserId == user.Id).ToListAsync(cancellationToken);
        foreach (var a in acceptances) db.Remove(a);

        db.Remove(user);
        await db.SaveChangesAsync(cancellationToken);
    }
}
