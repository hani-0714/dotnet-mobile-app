namespace Cbt.Domain.Entities;

public class OtpChallenge
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public UserSession Session { get; set; } = null!;
    public Enums.OtpChannel Channel { get; set; }
    public string Destination { get; set; } = string.Empty;
    public string CodeHash { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public int AttemptCount { get; set; }
    public DateTime ResendAvailableAt { get; set; }
    public bool IsUsed { get; set; }
    public string? PlainCodeForDev { get; set; }
}
