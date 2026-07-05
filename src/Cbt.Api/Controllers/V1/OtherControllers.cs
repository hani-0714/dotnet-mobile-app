using Asp.Versioning;
using Cbt.Api.Extensions;
using Cbt.Application.DTOs;
using Cbt.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cbt.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/migration")]
public class MigrationController(IMigrationService service) : ControllerBase
{
    [HttpPost("start")]
    public Task<FlowResponse> Start([FromBody] IcNumberRequest request, CancellationToken ct)
        => service.StartAsync(request, ct);

    [HttpPut("contact")]
    public Task<FlowResponse> UpdateContact([FromBody] UpdateContactRequest request, CancellationToken ct)
        => service.UpdateContactAsync(HttpContext.GetSessionToken()!, request, ct);

    [HttpPost("verify-mobile-otp")]
    public Task<FlowResponse> VerifyMobileOtp([FromBody] OtpVerifyRequest request, CancellationToken ct)
        => service.VerifyMobileOtpAsync(HttpContext.GetSessionToken()!, request, ct);

    [HttpPost("verify-email-otp")]
    public Task<FlowResponse> VerifyEmailOtp([FromBody] OtpVerifyRequest request, CancellationToken ct)
        => service.VerifyEmailOtpAsync(HttpContext.GetSessionToken()!, request, ct);

    [HttpPost("accept-terms")]
    public Task<FlowResponse> AcceptTerms(CancellationToken ct)
        => service.AcceptTermsAsync(HttpContext.GetSessionToken()!, ct);

    [HttpPost("set-pin")]
    public Task<FlowResponse> SetPin([FromBody] SetPinRequest request, CancellationToken ct)
        => service.SetPinAsync(HttpContext.GetSessionToken()!, request, ct);

    [HttpPost("confirm-pin")]
    public Task<FlowResponse> ConfirmPin([FromBody] ConfirmPinRequest request, CancellationToken ct)
        => service.ConfirmPinAsync(HttpContext.GetSessionToken()!, request, ct);

    [HttpPost("biometric-preference")]
    public Task<FlowResponse> BiometricPreference([FromBody] BiometricPreferenceRequest request, CancellationToken ct)
        => service.SetBiometricPreferenceAsync(HttpContext.GetSessionToken()!, request, ct);
}

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthController(ILoginService service) : ControllerBase
{
    [HttpPost("login/initiate")]
    public Task<FlowResponse> Initiate([FromBody] IcNumberRequest request, CancellationToken ct)
        => service.InitiateAsync(request, ct);

    [HttpPost("login/verify-otp")]
    public Task<FlowResponse> VerifyOtp([FromBody] OtpVerifyRequest request, CancellationToken ct)
        => service.VerifyOtpAsync(HttpContext.GetSessionToken()!, request, ct);

    [HttpPost("login/verify-pin")]
    public Task<FlowResponse> VerifyPin([FromBody] PinRequest request, CancellationToken ct)
        => service.VerifyPinAsync(HttpContext.GetSessionToken()!, request, ct);

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        await service.LogoutAsync(HttpContext.GetSessionToken()!, ct);
        return NoContent();
    }
}

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/otp")]
public class OtpController(IOtpFlowService service) : ControllerBase
{
    [HttpPost("resend")]
    public Task<FlowResponse> Resend([FromBody] OtpResendRequest request, CancellationToken ct)
        => service.ResendAsync(HttpContext.GetSessionToken()!, request, ct);
}

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/content")]
public class ContentController(IContentService service) : ControllerBase
{
    [HttpGet("privacy-policy")]
    public Task<LegalContentResponse> Privacy([FromQuery] string lang = "en", CancellationToken ct = default)
        => service.GetPrivacyPolicyAsync(lang, ct);

    [HttpGet("terms")]
    public Task<LegalContentResponse> Terms([FromQuery] string lang = "en", CancellationToken ct = default)
        => service.GetTermsAsync(lang, ct);

    [HttpGet("promotions")]
    public Task<IReadOnlyList<PromotionDto>> Promotions([FromQuery] string lang = "en", CancellationToken ct = default)
        => service.GetPromotionsAsync(lang, ct);
}

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
public class DashboardController(IDashboardService service) : ControllerBase
{
    [HttpGet("dashboard")]
    public Task<DashboardResponse> Dashboard([FromQuery] string lang = "en", CancellationToken ct = default)
        => service.GetDashboardAsync(HttpContext.GetSessionToken()!, lang, ct);
}

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/profile")]
public class ProfileController(IProfileService service) : ControllerBase
{
    [HttpGet]
    public Task<ProfileResponse> Get(CancellationToken ct)
        => service.GetProfileAsync(HttpContext.GetSessionToken()!, ct);

    [HttpPut]
    public Task<ProfileResponse> Update([FromBody] UpdateProfileRequest request, CancellationToken ct)
        => service.UpdateProfileAsync(HttpContext.GetSessionToken()!, request, ct);

    [HttpPut("contact")]
    public Task<FlowResponse> UpdateContact([FromBody] UpdateContactRequest request, CancellationToken ct)
        => service.UpdateContactAsync(HttpContext.GetSessionToken()!, request, ct);

    [HttpPost("verify-mobile-otp")]
    public Task<FlowResponse> VerifyMobileOtp([FromBody] OtpVerifyRequest request, CancellationToken ct)
        => service.VerifyMobileOtpAsync(HttpContext.GetSessionToken()!, request, ct);

    [HttpPost("verify-email-otp")]
    public Task<FlowResponse> VerifyEmailOtp([FromBody] OtpVerifyRequest request, CancellationToken ct)
        => service.VerifyEmailOtpAsync(HttpContext.GetSessionToken()!, request, ct);

    [HttpPut("biometric")]
    public Task<ProfileResponse> Biometric([FromBody] BiometricPreferenceRequest request, CancellationToken ct)
        => service.UpdateBiometricAsync(HttpContext.GetSessionToken()!, request, ct);
}

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/security")]
public class SecurityController(ISecurityService service) : ControllerBase
{
    [HttpPost("change-pin")]
    public async Task<IActionResult> ChangePin([FromBody] ChangePinRequest request, CancellationToken ct)
    {
        await service.ChangePinAsync(HttpContext.GetSessionToken()!, request, ct);
        return NoContent();
    }

    [HttpPost("emergency-pin")]
    public async Task<IActionResult> EmergencyPin([FromBody] EmergencyPinRequest request, CancellationToken ct)
    {
        await service.SetEmergencyPinAsync(HttpContext.GetSessionToken()!, request, ct);
        return NoContent();
    }
}
