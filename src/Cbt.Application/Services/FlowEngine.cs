using System.Security.Cryptography;
using System.Text;
using Cbt.Application.Abstractions;
using Cbt.Application.Common;
using Cbt.Application.DTOs;
using Cbt.Application.Helpers;
using Cbt.Application.Options;
using Cbt.Application.Security;
using Cbt.Application.Validation;
using Cbt.Domain.Entities;
using Cbt.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Cbt.Application.Services;

public sealed class FlowEngine
{
    private readonly IApplicationDbContext _db;
    private readonly ISessionTokenService _tokens;
    private readonly IPinHasher _pinHasher;
    private readonly IMobileNormalizer _mobileNormalizer;
    private readonly ICustomerIdentifierValidator _icValidator;
    private readonly IOtpSender _otpSender;
    private readonly IPendingUserCleanupService _cleanup;
    private readonly AppSettings _settings;
    private readonly IHostEnvironment _environment;

    public FlowEngine(
        IApplicationDbContext db,
        ISessionTokenService tokens,
        IPinHasher pinHasher,
        IMobileNormalizer mobileNormalizer,
        ICustomerIdentifierValidator icValidator,
        IOtpSender otpSender,
        IPendingUserCleanupService cleanup,
        IOptions<AppSettings> settings,
        IHostEnvironment environment)
    {
        _db = db;
        _tokens = tokens;
        _pinHasher = pinHasher;
        _mobileNormalizer = mobileNormalizer;
        _icValidator = icValidator;
        _otpSender = otpSender;
        _cleanup = cleanup;
        _settings = settings.Value;
        _environment = environment;
    }

    public string NormalizeIc(string ic) => _icValidator.Normalize(ic);

    public void ValidateIc(string ic)
    {
        if (!_icValidator.IsValid(ic))
            throw new AppException(ErrorCodes.ValidationFailed, "IC Number must be exactly 12 digits.", 400);
    }

    public string NormalizeMobile(string mobile) => _mobileNormalizer.Normalize(mobile);

    public async Task CleanupAsync(string? ic = null, CancellationToken ct = default)
    {
        if (ic is not null)
            await _cleanup.CleanupExpiredPendingUserByIcAsync(ic, ct);
        else
            await _cleanup.CleanupExpiredPendingUsersAsync(ct);
    }

    public async Task<SessionContext> ResolveSessionAsync(string token, SessionKind? requiredKind = null, CancellationToken ct = default)
    {
        var hash = _tokens.HashToken(token);
        var session = await _db.UserSessions
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.SessionTokenHash == hash && !s.IsRevoked, ct)
            ?? throw new AppException(ErrorCodes.UnauthorizedSession, "Invalid session token.", 401);

        if (session.ExpiresAt < DateTime.UtcNow)
            throw new AppException(ErrorCodes.SessionExpired, "Session has expired.", 401);

        if (requiredKind.HasValue && session.SessionKind != requiredKind)
            throw new AppException(ErrorCodes.UnauthorizedSession, "Session type not authorized for this endpoint.", 401);

        return new SessionContext { Session = session, User = session.User, PlainToken = token };
    }

    public async Task<User?> FindUserByIcAsync(string ic, CancellationToken ct = default)
    {
        var normalized = NormalizeIc(ic);
        return await _db.Users.FirstOrDefaultAsync(u => u.IcNumber == normalized, ct);
    }

    public async Task EnsureMobileAvailableAsync(string normalizedMobile, Guid? excludeUserId, CancellationToken ct = default)
    {
        var exists = await _db.Users.AnyAsync(u =>
            u.NormalizedMobileNumber == normalizedMobile &&
            (u.UserStatus == UserStatus.Pending || u.UserStatus == UserStatus.Active) &&
            (excludeUserId == null || u.Id != excludeUserId), ct);

        if (exists)
            throw new AppException(ErrorCodes.MobileAlreadyExists, "Mobile number is already registered.", 409);
    }

    public (UserSession Session, string Token) CreateSession(User user, FlowType flow, OnboardingStep step, SessionKind kind)
    {
        var (plain, hash) = _tokens.CreateToken();
        var expires = kind == SessionKind.Authenticated
            ? DateTime.UtcNow.AddHours(_settings.AuthenticatedSessionHours)
            : DateTime.UtcNow.AddMinutes(_settings.OnboardingSessionMinutes);

        var session = new UserSession
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            SessionTokenHash = hash,
            FlowType = flow,
            CurrentStep = step.ToString(),
            SessionKind = kind,
            ExpiresAt = expires,
            CreatedAt = DateTime.UtcNow
        };

        _db.Add(session);
        user.OnboardingStep = step.ToString();
        user.UpdatedAt = DateTime.UtcNow;
        return (session, plain);
    }

    public void RotateSessionToken(UserSession session, out string plainToken)
    {
        var (plain, hash) = _tokens.CreateToken();
        session.SessionTokenHash = hash;
        plainToken = plain;
        if (session.SessionKind == SessionKind.Onboarding)
            session.ExpiresAt = DateTime.UtcNow.AddMinutes(_settings.OnboardingSessionMinutes);
    }

    public async Task<string?> CreateOtpAsync(UserSession session, OtpChannel channel, string destination, string purpose, CancellationToken ct)
    {
        var code = ShouldExposeOtp()
            ? new string('0', _settings.OtpCodeLength)
            : RandomNumberGenerator.GetInt32(0, (int)Math.Pow(10, _settings.OtpCodeLength))
                .ToString($"D{_settings.OtpCodeLength}");
        var hash = HashOtp(code);

        var challenge = new OtpChallenge
        {
            Id = Guid.NewGuid(),
            SessionId = session.Id,
            Channel = channel,
            Destination = destination,
            CodeHash = hash,
            Purpose = purpose,
            ExpiresAt = DateTime.UtcNow.AddMinutes(5),
            AttemptCount = 0,
            ResendAvailableAt = DateTime.UtcNow.AddSeconds(_settings.OtpResendSeconds),
            PlainCodeForDev = ShouldExposeOtp() ? code : null
        };
        _db.Add(challenge);
        await _otpSender.SendAsync(destination, channel.ToString(), code, ct);
        return ShouldExposeOtp() ? code : null;
    }

    public async Task VerifyOtpAsync(SessionContext ctx, string code, OnboardingStep expectedStep, CancellationToken ct)
    {
        StepHelper.EnsureStep(expectedStep, Enum.Parse<OnboardingStep>(ctx.Session.CurrentStep));

        var challenge = await _db.OtpChallenges
            .Where(o => o.SessionId == ctx.Session.Id && !o.IsUsed)
            .OrderByDescending(o => o.ExpiresAt)
            .FirstOrDefaultAsync(ct)
            ?? throw new AppException(ErrorCodes.InvalidOtp, "No active OTP challenge.", 400);

        if (challenge.ExpiresAt < DateTime.UtcNow)
            throw new AppException(ErrorCodes.OtpExpired, "OTP has expired.", 400);

        if (challenge.AttemptCount >= _settings.OtpMaxAttempts)
            throw new AppException(ErrorCodes.OtpMaxAttempts, "Maximum OTP attempts exceeded.", 429);

        challenge.AttemptCount++;
        if (!VerifyOtpHash(code, challenge.CodeHash))
            throw new AppException(ErrorCodes.InvalidOtp, "Incorrect OTP.", 400);

        challenge.IsUsed = true;
    }

    public void ValidatePinFormat(string pin)
    {
        if (pin.Length != _settings.PinLength || !pin.All(char.IsDigit))
            throw new AppException(ErrorCodes.ValidationFailed, $"PIN must be {_settings.PinLength} digits.", 400);
    }

    public async Task CheckPinLockoutAsync(User user, CancellationToken ct)
    {
        if (user.PinLockedUntil.HasValue && user.PinLockedUntil > DateTime.UtcNow)
            throw new AppException(ErrorCodes.PinLocked, "PIN is locked due to too many failed attempts.", 423);

        await Task.CompletedTask;
    }

    public async Task<bool> VerifyPinAsync(User user, string pin, CancellationToken ct)
    {
        await CheckPinLockoutAsync(user, ct);
        if (string.IsNullOrEmpty(user.PinHash) || !_pinHasher.Verify(user, user.PinHash, pin))
        {
            user.PinFailedAttempts++;
            if (user.PinFailedAttempts >= _settings.PinMaxAttempts)
                user.PinLockedUntil = DateTime.UtcNow.AddMinutes(_settings.PinLockoutMinutes);
            user.UpdatedAt = DateTime.UtcNow;
            return false;
        }

        user.PinFailedAttempts = 0;
        user.PinLockedUntil = null;
        user.UpdatedAt = DateTime.UtcNow;
        return true;
    }

    public FlowResponse BuildResponse(UserSession session, User user, string token, string? devOtp = null)
    {
        var step = Enum.Parse<OnboardingStep>(session.CurrentStep);
        var latestOtp = _db.OtpChallenges
            .Where(o => o.SessionId == session.Id && !o.IsUsed)
            .OrderByDescending(o => o.ExpiresAt)
            .FirstOrDefault();

        var resendSeconds = latestOtp is null
            ? 0
            : Math.Max(0, (int)(latestOtp.ResendAvailableAt - DateTime.UtcNow).TotalSeconds);

        return new FlowResponse(
            token,
            session.CurrentStep,
            StepHelper.GetUiLabel(session.FlowType, step),
            MaskingHelper.MaskPhone(user.MobileNumber),
            MaskingHelper.MaskEmail(user.Email),
            resendSeconds,
            devOtp ?? latestOtp?.PlainCodeForDev);
    }

    public async Task SaveAsync(CancellationToken ct) => await _db.SaveChangesAsync(ct);

    public void AddEntity<T>(T entity) where T : class => _db.Add(entity);

    public string HashPin(User user, string pin)
    {
        ValidatePinFormat(pin);
        return _pinHasher.Hash(user, pin);
    }

    public bool VerifyPinHash(User user, string hash, string pin) => _pinHasher.Verify(user, hash, pin);

    public int AuthenticatedSessionHours => _settings.AuthenticatedSessionHours;

    public async Task<IReadOnlyList<LegalDocument>> GetActiveLegalDocsAsync(string lang, CancellationToken ct)
    {
        var language = lang is "ms" or "my" ? "ms" : "en";
        return await _db.LegalDocuments
            .Where(d => d.IsActive && d.Language == language)
            .ToListAsync(ct);
    }

    public void AdvanceStep(UserSession session, OnboardingStep step) => session.CurrentStep = step.ToString();

    public void PromoteToAuthenticated(UserSession session)
    {
        session.SessionKind = SessionKind.Authenticated;
        session.CurrentStep = OnboardingStep.Complete.ToString();
        session.ExpiresAt = DateTime.UtcNow.AddHours(_settings.AuthenticatedSessionHours);
    }

    private bool ShouldExposeOtp() =>
        _environment.IsDevelopment() && _settings.ExposeOtpInDevelopment;

    private static string HashOtp(string code)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(code));
        return Convert.ToHexString(bytes);
    }

    private static bool VerifyOtpHash(string code, string hash) =>
        HashOtp(code).Equals(hash, StringComparison.OrdinalIgnoreCase);
}
