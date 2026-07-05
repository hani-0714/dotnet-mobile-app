namespace Cbt.Application.DTOs;

public record FlowResponse(
    string SessionToken,
    string CurrentStep,
    string? UiStepLabel,
    string? MaskedPhone,
    string? MaskedEmail,
    int? ResendAvailableInSeconds,
    string? DevOtpCode = null);

public record DashboardResponse(string Greeting, IReadOnlyList<PromotionDto> Promotions);

public record PromotionDto(Guid Id, string Title, string Subtitle, string? ImageUrl, string Category);

public record ProfileResponse(
    Guid UserId,
    string CustomerName,
    string IcNumber,
    string MobileNumber,
    string Email,
    string PreferredLanguage,
    bool IsBiometricEnabled);

public record LegalContentResponse(Guid Id, string Version, string Content);

public record AccountExistsResponse(bool CanLogin);
