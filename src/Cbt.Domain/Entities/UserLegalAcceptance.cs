namespace Cbt.Domain.Entities;

public class UserLegalAcceptance
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid LegalDocumentId { get; set; }
    public LegalDocument LegalDocument { get; set; } = null!;
    public DateTime AcceptedAt { get; set; }
}
