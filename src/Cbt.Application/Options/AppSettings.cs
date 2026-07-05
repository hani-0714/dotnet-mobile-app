namespace Cbt.Application.Options;

public class AppSettings
{
    public const string SectionName = "AppSettings";

    public int OtpCodeLength { get; set; } = 4;
    public int PinLength { get; set; } = 6;
    public int OtpResendSeconds { get; set; } = 120;
    public int OtpMaxAttempts { get; set; } = 5;
    public int PinMaxAttempts { get; set; } = 5;
    public int PinLockoutMinutes { get; set; } = 15;
    public int OnboardingSessionMinutes { get; set; } = 30;
    public int AuthenticatedSessionHours { get; set; } = 24;
    public bool ExposeOtpInDevelopment { get; set; }
    public MobileNumberOptions MobileNumber { get; set; } = new();
    public TwilioOptions Twilio { get; set; } = new();
    public SmtpOptions Smtp { get; set; } = new();
}

public sealed class MobileNumberOptions
{
    public string DefaultCountryCode { get; set; } = "+60";
}

public sealed class TwilioOptions
{
    public string AccountSid { get; set; } = string.Empty;
    public string AuthToken { get; set; } = string.Empty;
    public string FromNumber { get; set; } = string.Empty;
}

public sealed class SmtpOptions
{
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "Koperasi Tentera";
}
