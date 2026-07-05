namespace Cbt.Application.Abstractions;

public interface IOtpSender
{
    Task SendAsync(string destination, string channel, string code, CancellationToken cancellationToken = default);
}
