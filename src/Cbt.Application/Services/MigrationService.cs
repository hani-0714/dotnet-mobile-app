using Cbt.Application.DTOs;
using Cbt.Domain.Enums;

namespace Cbt.Application.Services;

public sealed class MigrationService(FlowEngine engine) : IMigrationService
{
    public async Task<FlowResponse> StartAsync(IcNumberRequest request, CancellationToken cancellationToken = default)
    {
        engine.ValidateIc(request.IcNumber);
        var ic = engine.NormalizeIc(request.IcNumber);
        await engine.CleanupAsync(ic, cancellationToken);

        var user = await engine.FindUserByIcAsync(ic, cancellationToken)
            ?? throw new Common.AppException(Common.ErrorCodes.UserNotFound, "User not found.", 404);

        if (user.UserStatus == UserStatus.Active)
            throw new Common.AppException(Common.ErrorCodes.AlreadyMigrated, "User has already completed migration.", 409);

        if (user.UserStatus != UserStatus.Legacy && user.UserStatus != UserStatus.Pending)
            throw new Common.AppException(Common.ErrorCodes.UserNotFound, "User not eligible for migration.", 404);

        user.UserStatus = UserStatus.Pending;
        user.OnboardingStep = OnboardingStep.MobileOtp.ToString();
        var (session, token) = engine.CreateSession(user, FlowType.Migration, OnboardingStep.MobileOtp, SessionKind.Onboarding);
        var otp = await engine.CreateOtpAsync(session, OtpChannel.Phone, user.MobileNumber, "mobile", cancellationToken);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(session, user, token, otp);
    }

    public Task<FlowResponse> UpdateContactAsync(string sessionToken, UpdateContactRequest request, CancellationToken cancellationToken = default)
        => new RegistrationService(engine).UpdateContactAsync(sessionToken, request, cancellationToken);

    public async Task<FlowResponse> VerifyMobileOtpAsync(string sessionToken, OtpVerifyRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Onboarding, cancellationToken);
        await engine.VerifyOtpAsync(ctx, request.Code, OnboardingStep.MobileOtp, cancellationToken);
        ctx.User.IsMobileVerified = true;
        engine.AdvanceStep(ctx.Session, OnboardingStep.EmailOtp);
        engine.RotateSessionToken(ctx.Session, out var token);
        var otp = await engine.CreateOtpAsync(ctx.Session, OtpChannel.Email, ctx.User.Email, "email", cancellationToken);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, token, otp);
    }

    public async Task<FlowResponse> VerifyEmailOtpAsync(string sessionToken, OtpVerifyRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Onboarding, cancellationToken);
        await engine.VerifyOtpAsync(ctx, request.Code, OnboardingStep.EmailOtp, cancellationToken);
        ctx.User.IsEmailVerified = true;
        engine.AdvanceStep(ctx.Session, OnboardingStep.Terms);
        engine.RotateSessionToken(ctx.Session, out var token);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, token);
    }

    public Task<FlowResponse> AcceptTermsAsync(string sessionToken, CancellationToken cancellationToken = default)
        => new RegistrationService(engine).AcceptTermsAsync(sessionToken, cancellationToken);

    public Task<FlowResponse> SetPinAsync(string sessionToken, SetPinRequest request, CancellationToken cancellationToken = default)
        => new RegistrationService(engine).SetPinAsync(sessionToken, request, cancellationToken);

    public Task<FlowResponse> ConfirmPinAsync(string sessionToken, ConfirmPinRequest request, CancellationToken cancellationToken = default)
        => new RegistrationService(engine).ConfirmPinAsync(sessionToken, request, cancellationToken);

    public Task<FlowResponse> SetBiometricPreferenceAsync(string sessionToken, BiometricPreferenceRequest request, CancellationToken cancellationToken = default)
        => new RegistrationService(engine).SetBiometricPreferenceAsync(sessionToken, request, cancellationToken);
}
