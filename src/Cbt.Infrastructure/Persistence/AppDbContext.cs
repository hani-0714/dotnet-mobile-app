using Cbt.Application.Abstractions;
using Cbt.Domain.Entities;
using Cbt.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Cbt.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IApplicationDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<OtpChallenge> OtpChallenges => Set<OtpChallenge>();
    public DbSet<LegalDocument> LegalDocuments => Set<LegalDocument>();
    public DbSet<UserLegalAcceptance> UserLegalAcceptances => Set<UserLegalAcceptance>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    IQueryable<User> IApplicationDbContext.Users => Users;
    IQueryable<UserSession> IApplicationDbContext.UserSessions => UserSessions;
    IQueryable<OtpChallenge> IApplicationDbContext.OtpChallenges => OtpChallenges;
    IQueryable<LegalDocument> IApplicationDbContext.LegalDocuments => LegalDocuments;
    IQueryable<UserLegalAcceptance> IApplicationDbContext.UserLegalAcceptances => UserLegalAcceptances;
    IQueryable<Promotion> IApplicationDbContext.Promotions => Promotions;
    IQueryable<AuditEvent> IApplicationDbContext.AuditEvents => AuditEvents;

    void IApplicationDbContext.Add<T>(T entity) => Set<T>().Add(entity);
    void IApplicationDbContext.Remove<T>(T entity) => Set<T>().Remove(entity);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.IcNumber).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.NormalizedMobileNumber)
                .IsUnique()
                .HasFilter("[UserStatus] IN ('Pending', 'Active')");
            e.Property(x => x.UserStatus).HasConversion<string>();
            e.Property(x => x.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<UserSession>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.SessionTokenHash, x.ExpiresAt });
            e.Property(x => x.FlowType).HasConversion<string>();
            e.Property(x => x.SessionKind).HasConversion<string>();
            e.HasOne(x => x.User).WithMany(u => u.Sessions).HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<OtpChallenge>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.Destination, x.Purpose, x.ExpiresAt });
            e.Property(x => x.Channel).HasConversion<string>();
            e.HasOne(x => x.Session).WithMany(s => s.OtpChallenges).HasForeignKey(x => x.SessionId);
        });

        modelBuilder.Entity<LegalDocument>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.DocumentType).HasConversion<string>();
        });

        modelBuilder.Entity<Promotion>(e => e.HasKey(x => x.Id));
        modelBuilder.Entity<UserLegalAcceptance>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.LegalAcceptances).HasForeignKey(x => x.UserId);
            e.HasOne(x => x.LegalDocument).WithMany().HasForeignKey(x => x.LegalDocumentId);
        });

        modelBuilder.Entity<AuditEvent>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.AuditEvents).HasForeignKey(x => x.UserId);
        });
    }
}
