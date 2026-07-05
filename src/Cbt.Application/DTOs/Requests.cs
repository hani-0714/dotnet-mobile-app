namespace Cbt.Application.DTOs;

public record RegistrationStep1Request(
    string CustomerName,
    string IcNumber,
    string MobileNumber,
    string Email,
    string PreferredLanguage);

public record IcNumberRequest(string IcNumber);

public record OtpVerifyRequest(string Code);

public record OtpResendRequest(string Channel);

public record PinRequest(string Pin);

public record SetPinRequest(string Pin);

public record ConfirmPinRequest(string Pin);

public record BiometricPreferenceRequest(bool Enabled);

public record UpdateContactRequest(string? MobileNumber, string? Email);

public record UpdateProfileRequest(string? CustomerName, string? PreferredLanguage);

public record ChangePinRequest(string CurrentPin, string NewPin, string ConfirmPin);

public record EmergencyPinRequest(string Pin, string ConfirmPin);
