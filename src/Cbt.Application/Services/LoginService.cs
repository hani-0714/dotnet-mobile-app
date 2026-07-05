using Cbt.Application.DTOs;
using Cbt.Domain.Enums;

namespace Cbt.Application.Services;

public sealed class LoginService(FlowEngine engine) : ILoginService
{
    public async Task<FlowResponse> InitiateAsync(IcNumberRequest request, CancellationToken cancellationToken = default)
    {
        engine.ValidateIc(request.IcNumber);
        var ic = engine.NormalizeIc(request.IcNumber);
        await engine.CleanupAsync(ic, cancellationToken);

        var user = await engine.FindUserByIcAsync(ic, cancellationToken)
            ?? throw new Common.AppException(Common.ErrorCodes.UserNotFound, "User not found.", 404);

        if (user.UserStatus == UserStatus.Pending)
            throw new Common.AppException(Common.ErrorCodes.RegistrationIncomplete, "Registration is not complete.", 409);

        if (user.UserStatus != UserStatus.Active)
            throw new Common.AppException(Common.ErrorCodes.UserNotFound, "User account is not active.", 404);

        var (session, token) = engine.CreateSession(user, FlowType.Login, OnboardingStep.MobileOtp, SessionKind.Onboarding);
        var otp = await engine.CreateOtpAsync(session, OtpChannel.Phone, user.MobileNumber, "login-mobile", cancellationToken);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(session, user, token, otp);
    }

    public async Task<FlowResponse> VerifyOtpAsync(string sessionToken, OtpVerifyRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Onboarding, cancellationToken);
        await engine.VerifyOtpAsync(ctx, request.Code, OnboardingStep.MobileOtp, cancellationToken);
        engine.AdvanceStep(ctx.Session, OnboardingStep.PinVerify);
        engine.RotateSessionToken(ctx.Session, out var token);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, token);
    }

    public async Task<FlowResponse> VerifyPinAsync(string sessionToken, PinRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Onboarding, cancellationToken);
        Helpers.StepHelper.EnsureStep(OnboardingStep.PinVerify, Enum.Parse<OnboardingStep>(ctx.Session.CurrentStep));

        if (!await engine.VerifyPinAsync(ctx.User, request.Pin, cancellationToken))
        {
            await engine.SaveAsync(cancellationToken);
            throw new Common.AppException(Common.ErrorCodes.InvalidPin, "Incorrect PIN.", 400);
        }

        engine.PromoteToAuthenticated(ctx.Session);
        engine.RotateSessionToken(ctx.Session, out var token);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, token);
    }

    public async Task LogoutAsync(string sessionToken, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Authenticated, cancellationToken);
        ctx.Session.IsRevoked = true;
        await engine.SaveAsync(cancellationToken);
    }
}
