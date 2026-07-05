using Cbt.Application.Abstractions;
using Cbt.Application.DTOs;
using Cbt.Domain.Enums;

namespace Cbt.Application.Services;

public sealed class RegistrationService(FlowEngine engine) : IRegistrationService
{
    public async Task<FlowResponse> Step1Async(RegistrationStep1Request request, CancellationToken cancellationToken = default)
    {
        engine.ValidateIc(request.IcNumber);
        var ic = engine.NormalizeIc(request.IcNumber);
        var mobile = engine.NormalizeMobile(request.MobileNumber);

        await engine.CleanupAsync(ic, cancellationToken);

        var existing = await engine.FindUserByIcAsync(ic, cancellationToken);
        if (existing is not null)
        {
            if (existing.UserStatus == UserStatus.Pending)
            {
                var (session, token) = engine.CreateSession(existing, FlowType.Registration,
                    Enum.Parse<OnboardingStep>(existing.OnboardingStep), SessionKind.Onboarding);
                var devOtp = await engine.CreateOtpAsync(session, OtpChannel.Phone, existing.MobileNumber, "mobile", cancellationToken);
                await engine.SaveAsync(cancellationToken);
                return engine.BuildResponse(session, existing, token, devOtp);
            }

            throw new Common.AppException(Common.ErrorCodes.AccountAlreadyExists,
                "Account already exists.", 409) { Extensions = new AccountExistsResponse(true) };
        }

        await engine.EnsureMobileAvailableAsync(mobile, null, cancellationToken);

        var user = new Domain.Entities.User
        {
            Id = Guid.NewGuid(),
            CustomerName = request.CustomerName.Trim(),
            IcNumber = ic,
            MobileNumber = request.MobileNumber.Trim(),
            NormalizedMobileNumber = mobile,
            Email = request.Email.Trim().ToLowerInvariant(),
            PreferredLanguage = request.PreferredLanguage,
            UserStatus = UserStatus.Pending,
            OnboardingStep = OnboardingStep.MobileOtp.ToString(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        engine.AddEntity(user);

        var (sess, tok) = engine.CreateSession(user, FlowType.Registration, OnboardingStep.MobileOtp, SessionKind.Onboarding);
        var otp = await engine.CreateOtpAsync(sess, OtpChannel.Phone, user.MobileNumber, "mobile", cancellationToken);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(sess, user, tok, otp);
    }

    public async Task<FlowResponse> UpdateContactAsync(string sessionToken, UpdateContactRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Onboarding, cancellationToken);
        Helpers.StepHelper.EnsureStep(OnboardingStep.EmailOtp, Enum.Parse<OnboardingStep>(ctx.Session.CurrentStep));

        if (!string.IsNullOrWhiteSpace(request.Email))
            ctx.User.Email = request.Email.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(request.MobileNumber))
        {
            var mobile = engine.NormalizeMobile(request.MobileNumber);
            await engine.EnsureMobileAvailableAsync(mobile, ctx.User.Id, cancellationToken);
            ctx.User.MobileNumber = request.MobileNumber.Trim();
            ctx.User.NormalizedMobileNumber = mobile;
        }
        ctx.User.UpdatedAt = DateTime.UtcNow;
        engine.RotateSessionToken(ctx.Session, out var token);
        var otp = await engine.CreateOtpAsync(ctx.Session, OtpChannel.Email, ctx.User.Email, "email", cancellationToken);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, token, otp);
    }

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

    public async Task<FlowResponse> AcceptTermsAsync(string sessionToken, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Onboarding, cancellationToken);
        Helpers.StepHelper.EnsureStep(OnboardingStep.Terms, Enum.Parse<OnboardingStep>(ctx.Session.CurrentStep));

        var docs = await engine.GetActiveLegalDocsAsync(ctx.User.PreferredLanguage, cancellationToken);
        foreach (var doc in docs)
        {
            engine.AddEntity(new Domain.Entities.UserLegalAcceptance
            {
                Id = Guid.NewGuid(),
                UserId = ctx.User.Id,
                LegalDocumentId = doc.Id,
                AcceptedAt = DateTime.UtcNow
            });
        }

        engine.AdvanceStep(ctx.Session, OnboardingStep.PinCreate);
        engine.RotateSessionToken(ctx.Session, out var token);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, token);
    }

    public async Task<FlowResponse> SetPinAsync(string sessionToken, SetPinRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Onboarding, cancellationToken);
        Helpers.StepHelper.EnsureStep(OnboardingStep.PinCreate, Enum.Parse<OnboardingStep>(ctx.Session.CurrentStep));
        ctx.Session.PendingPinHash = engine.HashPin(ctx.User, request.Pin);
        engine.AdvanceStep(ctx.Session, OnboardingStep.PinConfirm);
        engine.RotateSessionToken(ctx.Session, out var token);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, token);
    }

    public async Task<FlowResponse> ConfirmPinAsync(string sessionToken, ConfirmPinRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Onboarding, cancellationToken);
        Helpers.StepHelper.EnsureStep(OnboardingStep.PinConfirm, Enum.Parse<OnboardingStep>(ctx.Session.CurrentStep));
        if (ctx.Session.PendingPinHash is null || !engine.VerifyPinHash(ctx.User, ctx.Session.PendingPinHash, request.Pin))
            throw new Common.AppException(Common.ErrorCodes.PinMismatch, "PIN confirmation does not match.", 400);

        ctx.User.PinHash = ctx.Session.PendingPinHash;
        ctx.Session.PendingPinHash = null;
        engine.AdvanceStep(ctx.Session, OnboardingStep.Biometric);
        engine.RotateSessionToken(ctx.Session, out var token);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, token);
    }

    public async Task<FlowResponse> SetBiometricPreferenceAsync(string sessionToken, BiometricPreferenceRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Onboarding, cancellationToken);
        Helpers.StepHelper.EnsureStep(OnboardingStep.Biometric, Enum.Parse<OnboardingStep>(ctx.Session.CurrentStep));
        ctx.User.IsBiometricEnabled = request.Enabled;
        ctx.User.UserStatus = UserStatus.Active;
        engine.PromoteToAuthenticated(ctx.Session);
        engine.RotateSessionToken(ctx.Session, out var token);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, token);
    }

    public async Task<FlowResponse> GetStatusAsync(string sessionToken, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Onboarding, cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, sessionToken);
    }
}
