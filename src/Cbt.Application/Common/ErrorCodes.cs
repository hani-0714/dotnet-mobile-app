namespace Cbt.Application.Common;

public static class ErrorCodes
{
    public const string AccountAlreadyExists = "ACCOUNT_ALREADY_EXISTS";
    public const string MobileAlreadyExists = "MOBILE_ALREADY_EXISTS";
    public const string InvalidOtp = "INVALID_OTP";
    public const string OtpExpired = "OTP_EXPIRED";
    public const string OtpMaxAttempts = "OTP_MAX_ATTEMPTS";
    public const string PinMismatch = "PIN_MISMATCH";
    public const string InvalidPin = "INVALID_PIN";
    public const string PinLocked = "PIN_LOCKED";
    public const string SessionExpired = "SESSION_EXPIRED";
    public const string UserNotFound = "USER_NOT_FOUND";
    public const string InvalidStep = "INVALID_STEP";
    public const string UnauthorizedSession = "UNAUTHORIZED_SESSION";
    public const string AlreadyMigrated = "ALREADY_MIGRATED";
    public const string RegistrationIncomplete = "REGISTRATION_INCOMPLETE";
    public const string ValidationFailed = "VALIDATION_FAILED";
}
