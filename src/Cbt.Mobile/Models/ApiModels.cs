namespace Cbt.Mobile.Models;

public class FlowResponseModel
{
    public string SessionToken { get; set; } = string.Empty;
    public string CurrentStep { get; set; } = string.Empty;
    public string? UiStepLabel { get; set; }
    public string? MaskedPhone { get; set; }
    public string? MaskedEmail { get; set; }
    public int? ResendAvailableInSeconds { get; set; }
    public string? DevOtpCode { get; set; }
}

public class DashboardResponseModel
{
    public string Greeting { get; set; } = string.Empty;
    public List<PromotionModel> Promotions { get; set; } = [];
}

public class PromotionModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string Category { get; set; } = string.Empty;
}

public class ProfileResponseModel
{
    public Guid UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string IcNumber { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PreferredLanguage { get; set; } = "en";
    public bool IsBiometricEnabled { get; set; }
}

public class ProblemDetailsModel
{
    public string? Title { get; set; }
    public string? Detail { get; set; }
    public int? Status { get; set; }
}

public class LegalContentDto
{
    public Guid Id { get; set; }
    public string Version { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
