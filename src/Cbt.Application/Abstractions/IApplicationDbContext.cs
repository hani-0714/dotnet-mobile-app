using Cbt.Domain.Entities;
using Cbt.Domain.Enums;

namespace Cbt.Application.Abstractions;

public interface IApplicationDbContext
{
    IQueryable<User> Users { get; }
    IQueryable<UserSession> UserSessions { get; }
    IQueryable<OtpChallenge> OtpChallenges { get; }
    IQueryable<LegalDocument> LegalDocuments { get; }
    IQueryable<UserLegalAcceptance> UserLegalAcceptances { get; }
    IQueryable<Promotion> Promotions { get; }
    IQueryable<AuditEvent> AuditEvents { get; }

    void Add<T>(T entity) where T : class;
    void Remove<T>(T entity) where T : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
