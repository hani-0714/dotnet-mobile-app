using System.Net;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Text;
using Cbt.Application.Abstractions;
using Cbt.Application.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cbt.Infrastructure.Services;

public sealed class RealOtpSender(IOptions<AppSettings> options, IHttpClientFactory httpClientFactory, ILogger<RealOtpSender> logger) : IOtpSender
{
    public async Task SendAsync(string destination, string channel, string code, CancellationToken cancellationToken = default)
    {
        if (string.Equals(channel, "phone", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(channel, "sms", StringComparison.OrdinalIgnoreCase))
        {
            await SendSmsViaTwilioAsync(destination, code, cancellationToken);
        }
        else
        {
            await SendEmailViaSmtpAsync(destination, code, cancellationToken);
        }
    }

    private async Task SendSmsViaTwilioAsync(string phoneNumber, string code, CancellationToken ct)
    {
        var cfg = options.Value.Twilio;
        if (string.IsNullOrEmpty(cfg.AccountSid) || string.IsNullOrEmpty(cfg.AuthToken))
        {
            logger.LogWarning("Twilio not configured - SMS to {Phone} with code {Code} was NOT sent", phoneNumber, code);
            return;
        }

        var client = httpClientFactory.CreateClient("twilio");
        client.BaseAddress = new Uri($"https://api.twilio.com/2010-04-01/Accounts/{cfg.AccountSid}/");
        var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{cfg.AccountSid}:{cfg.AuthToken}"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

        var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["To"] = phoneNumber,
            ["From"] = cfg.FromNumber,
            ["Body"] = $"Your Koperasi Tentera verification code is: {code}"
        });

        var response = await client.PostAsync("Messages.json", content, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            logger.LogError("Twilio SMS failed: {Status} {Body}", response.StatusCode, body);
        }
        else
        {
            logger.LogInformation("SMS sent to {Phone}", phoneNumber);
        }
    }

    private async Task SendEmailViaSmtpAsync(string email, string code, CancellationToken ct)
    {
        var cfg = options.Value.Smtp;
        if (string.IsNullOrEmpty(cfg.Username) || string.IsNullOrEmpty(cfg.Password))
        {
            logger.LogWarning("SMTP not configured - Email to {Email} with code {Code} was NOT sent", email, code);
            return;
        }

        using var smtpClient = new SmtpClient(cfg.Host, cfg.Port)
        {
            Credentials = new NetworkCredential(cfg.Username, cfg.Password),
            EnableSsl = true
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(cfg.FromEmail, cfg.FromName),
            Subject = "Your Koperasi Tentera Verification Code",
            Body = $"""
                <html>
                <body style="font-family: 'Poppins', Arial, sans-serif; padding: 20px;">
                    <h2 style="color: #4A148C;">Koperasi Tentera</h2>
                    <p>Your verification code is:</p>
                    <h1 style="color: #9C27B0; letter-spacing: 8px; font-size: 36px;">{code}</h1>
                    <p style="color: #757575;">This code expires in 2 minutes. Do not share it with anyone.</p>
                </body>
                </html>
                """,
            IsBodyHtml = true
        };
        mailMessage.To.Add(email);

        await smtpClient.SendMailAsync(mailMessage, ct);
        logger.LogInformation("Email OTP sent to {Email}", email);
    }
}
