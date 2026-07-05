using Cbt.Application.DTOs;

namespace Cbt.Application.Services;

public interface IRegistrationService
{
    Task<FlowResponse> Step1Async(RegistrationStep1Request request, CancellationToken cancellationToken = default);
    Task<FlowResponse> UpdateContactAsync(string sessionToken, UpdateContactRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> VerifyMobileOtpAsync(string sessionToken, OtpVerifyRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> VerifyEmailOtpAsync(string sessionToken, OtpVerifyRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> AcceptTermsAsync(string sessionToken, CancellationToken cancellationToken = default);
    Task<FlowResponse> SetPinAsync(string sessionToken, SetPinRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> ConfirmPinAsync(string sessionToken, ConfirmPinRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> SetBiometricPreferenceAsync(string sessionToken, BiometricPreferenceRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> GetStatusAsync(string sessionToken, CancellationToken cancellationToken = default);
}

public interface IMigrationService
{
    Task<FlowResponse> StartAsync(IcNumberRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> UpdateContactAsync(string sessionToken, UpdateContactRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> VerifyMobileOtpAsync(string sessionToken, OtpVerifyRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> VerifyEmailOtpAsync(string sessionToken, OtpVerifyRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> AcceptTermsAsync(string sessionToken, CancellationToken cancellationToken = default);
    Task<FlowResponse> SetPinAsync(string sessionToken, SetPinRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> ConfirmPinAsync(string sessionToken, ConfirmPinRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> SetBiometricPreferenceAsync(string sessionToken, BiometricPreferenceRequest request, CancellationToken cancellationToken = default);
}

public interface ILoginService
{
    Task<FlowResponse> InitiateAsync(IcNumberRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> VerifyOtpAsync(string sessionToken, OtpVerifyRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> VerifyPinAsync(string sessionToken, PinRequest request, CancellationToken cancellationToken = default);
    Task LogoutAsync(string sessionToken, CancellationToken cancellationToken = default);
}

public interface IOtpFlowService
{
    Task<FlowResponse> ResendAsync(string sessionToken, OtpResendRequest request, CancellationToken cancellationToken = default);
}

public interface IContentService
{
    Task<LegalContentResponse> GetPrivacyPolicyAsync(string lang, CancellationToken cancellationToken = default);
    Task<LegalContentResponse> GetTermsAsync(string lang, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PromotionDto>> GetPromotionsAsync(string lang, CancellationToken cancellationToken = default);
}

public interface IDashboardService
{
    Task<DashboardResponse> GetDashboardAsync(string sessionToken, string lang, CancellationToken cancellationToken = default);
}

public interface IProfileService
{
    Task<ProfileResponse> GetProfileAsync(string sessionToken, CancellationToken cancellationToken = default);
    Task<ProfileResponse> UpdateProfileAsync(string sessionToken, UpdateProfileRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> UpdateContactAsync(string sessionToken, UpdateContactRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> VerifyMobileOtpAsync(string sessionToken, OtpVerifyRequest request, CancellationToken cancellationToken = default);
    Task<FlowResponse> VerifyEmailOtpAsync(string sessionToken, OtpVerifyRequest request, CancellationToken cancellationToken = default);
    Task<ProfileResponse> UpdateBiometricAsync(string sessionToken, BiometricPreferenceRequest request, CancellationToken cancellationToken = default);
}

public interface ISecurityService
{
    Task ChangePinAsync(string sessionToken, ChangePinRequest request, CancellationToken cancellationToken = default);
    Task SetEmergencyPinAsync(string sessionToken, EmergencyPinRequest request, CancellationToken cancellationToken = default);
}
