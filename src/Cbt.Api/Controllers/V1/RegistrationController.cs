using Asp.Versioning;
using Cbt.Api.Extensions;
using Cbt.Application.DTOs;
using Cbt.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cbt.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/registration")]
public class RegistrationController(IRegistrationService service) : ControllerBase
{
    [HttpPost("step1")]
    public Task<FlowResponse> Step1([FromBody] RegistrationStep1Request request, CancellationToken ct)
        => service.Step1Async(request, ct);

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

    [HttpGet("status")]
    public Task<FlowResponse> Status(CancellationToken ct)
        => service.GetStatusAsync(HttpContext.GetSessionToken()!, ct);
}
