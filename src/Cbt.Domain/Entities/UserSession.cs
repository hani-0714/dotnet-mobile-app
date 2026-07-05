namespace Cbt.Domain.Entities;

public class UserSession
{
    public Guid Id { get; set; }
    public string SessionTokenHash { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Enums.FlowType FlowType { get; set; }
    public string CurrentStep { get; set; } = string.Empty;
    public Enums.SessionKind SessionKind { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public string? PendingPinHash { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<OtpChallenge> OtpChallenges { get; set; } = [];
}
