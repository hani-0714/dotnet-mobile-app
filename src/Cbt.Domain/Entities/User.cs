namespace Cbt.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string IcNumber { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string NormalizedMobileNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PinHash { get; set; }
    public string? EmergencyPinHash { get; set; }
    public bool IsBiometricEnabled { get; set; }
    public string PreferredLanguage { get; set; } = "en";
    public string OnboardingStep { get; set; } = string.Empty;
    public Enums.UserStatus UserStatus { get; set; } = Enums.UserStatus.Pending;
    public bool IsMobileVerified { get; set; }
    public bool IsEmailVerified { get; set; }
    public int PinFailedAttempts { get; set; }
    public DateTime? PinLockedUntil { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public byte[] RowVersion { get; set; } = [];

    public ICollection<UserSession> Sessions { get; set; } = [];
    public ICollection<UserLegalAcceptance> LegalAcceptances { get; set; } = [];
    public ICollection<AuditEvent> AuditEvents { get; set; } = [];
}
