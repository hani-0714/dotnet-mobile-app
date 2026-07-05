using Cbt.Application.DTOs;
using Cbt.Domain.Enums;

namespace Cbt.Application.Services;

public sealed class DashboardService(FlowEngine engine, ContentService content) : IDashboardService
{
    public async Task<DashboardResponse> GetDashboardAsync(string sessionToken, string lang, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Authenticated, cancellationToken);
        var promotions = await content.GetPromotionsAsync(lang, cancellationToken);
        var greeting = $"Hello, {ctx.User.CustomerName.Split(' ')[0]}";
        return new DashboardResponse(greeting, promotions);
    }
}

public sealed class ProfileService(FlowEngine engine) : IProfileService
{
    public async Task<ProfileResponse> GetProfileAsync(string sessionToken, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Authenticated, cancellationToken);
        return Map(ctx.User);
    }

    public async Task<ProfileResponse> UpdateProfileAsync(string sessionToken, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Authenticated, cancellationToken);
        if (!string.IsNullOrWhiteSpace(request.CustomerName))
            ctx.User.CustomerName = request.CustomerName.Trim();
        if (!string.IsNullOrWhiteSpace(request.PreferredLanguage))
            ctx.User.PreferredLanguage = request.PreferredLanguage;
        ctx.User.UpdatedAt = DateTime.UtcNow;
        await engine.SaveAsync(cancellationToken);
        return Map(ctx.User);
    }

    public async Task<FlowResponse> UpdateContactAsync(string sessionToken, UpdateContactRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Authenticated, cancellationToken);
        if (!string.IsNullOrWhiteSpace(request.MobileNumber))
        {
            var mobile = engine.NormalizeMobile(request.MobileNumber);
            await engine.EnsureMobileAvailableAsync(mobile, ctx.User.Id, cancellationToken);
            ctx.User.MobileNumber = request.MobileNumber.Trim();
            ctx.User.NormalizedMobileNumber = mobile;
            ctx.User.IsMobileVerified = false;
            engine.AdvanceStep(ctx.Session, OnboardingStep.MobileOtp);
            engine.RotateSessionToken(ctx.Session, out var token);
            var otp = await engine.CreateOtpAsync(ctx.Session, OtpChannel.Phone, ctx.User.MobileNumber, "profile-mobile", cancellationToken);
            await engine.SaveAsync(cancellationToken);
            return engine.BuildResponse(ctx.Session, ctx.User, token, otp);
        }

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            ctx.User.Email = request.Email.Trim().ToLowerInvariant();
            ctx.User.IsEmailVerified = false;
            engine.AdvanceStep(ctx.Session, OnboardingStep.EmailOtp);
            engine.RotateSessionToken(ctx.Session, out var token);
            var otp = await engine.CreateOtpAsync(ctx.Session, OtpChannel.Email, ctx.User.Email, "profile-email", cancellationToken);
            await engine.SaveAsync(cancellationToken);
            return engine.BuildResponse(ctx.Session, ctx.User, token, otp);
        }

        throw new Common.AppException(Common.ErrorCodes.ValidationFailed, "Mobile or email is required.", 400);
    }

    public async Task<FlowResponse> VerifyMobileOtpAsync(string sessionToken, OtpVerifyRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Authenticated, cancellationToken);
        await engine.VerifyOtpAsync(ctx, request.Code, OnboardingStep.MobileOtp, cancellationToken);
        ctx.User.IsMobileVerified = true;
        engine.PromoteToAuthenticated(ctx.Session);
        engine.RotateSessionToken(ctx.Session, out var token);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, token);
    }

    public async Task<FlowResponse> VerifyEmailOtpAsync(string sessionToken, OtpVerifyRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Authenticated, cancellationToken);
        await engine.VerifyOtpAsync(ctx, request.Code, OnboardingStep.EmailOtp, cancellationToken);
        ctx.User.IsEmailVerified = true;
        engine.PromoteToAuthenticated(ctx.Session);
        engine.RotateSessionToken(ctx.Session, out var token);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, token);
    }

    public async Task<ProfileResponse> UpdateBiometricAsync(string sessionToken, BiometricPreferenceRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Authenticated, cancellationToken);
        ctx.User.IsBiometricEnabled = request.Enabled;
        ctx.User.UpdatedAt = DateTime.UtcNow;
        await engine.SaveAsync(cancellationToken);
        return Map(ctx.User);
    }

    private static ProfileResponse Map(Domain.Entities.User user) => new(
        user.Id, user.CustomerName, user.IcNumber, user.MobileNumber, user.Email,
        user.PreferredLanguage, user.IsBiometricEnabled);
}

public sealed class SecurityService(FlowEngine engine) : ISecurityService
{
    public async Task ChangePinAsync(string sessionToken, ChangePinRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Authenticated, cancellationToken);
        if (request.NewPin != request.ConfirmPin)
            throw new Common.AppException(Common.ErrorCodes.PinMismatch, "New PIN confirmation does not match.", 400);

        if (!await engine.VerifyPinAsync(ctx.User, request.CurrentPin, cancellationToken))
            throw new Common.AppException(Common.ErrorCodes.InvalidPin, "Current PIN is incorrect.", 400);

        ctx.User.PinHash = engine.HashPin(ctx.User, request.NewPin);
        await engine.SaveAsync(cancellationToken);
    }

    public async Task SetEmergencyPinAsync(string sessionToken, EmergencyPinRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Authenticated, cancellationToken);
        if (request.Pin != request.ConfirmPin)
            throw new Common.AppException(Common.ErrorCodes.PinMismatch, "Emergency PIN confirmation does not match.", 400);

        ctx.User.EmergencyPinHash = engine.HashPin(ctx.User, request.Pin);
        await engine.SaveAsync(cancellationToken);
    }
}
