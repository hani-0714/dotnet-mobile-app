using Cbt.Application.DTOs;
using Cbt.Domain.Enums;

namespace Cbt.Application.Services;

public sealed class OtpFlowService(FlowEngine engine) : IOtpFlowService
{
    public async Task<FlowResponse> ResendAsync(string sessionToken, OtpResendRequest request, CancellationToken cancellationToken = default)
    {
        var ctx = await engine.ResolveSessionAsync(sessionToken, SessionKind.Onboarding, cancellationToken);
        var channel = request.Channel.Equals("email", StringComparison.OrdinalIgnoreCase) ? OtpChannel.Email : OtpChannel.Phone;
        var destination = channel == OtpChannel.Email ? ctx.User.Email : ctx.User.MobileNumber;
        var otp = await engine.CreateOtpAsync(ctx.Session, channel, destination, "resend", cancellationToken);
        engine.RotateSessionToken(ctx.Session, out var token);
        await engine.SaveAsync(cancellationToken);
        return engine.BuildResponse(ctx.Session, ctx.User, token, otp);
    }
}
