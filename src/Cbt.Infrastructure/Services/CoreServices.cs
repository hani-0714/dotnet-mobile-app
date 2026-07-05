using System.Security.Cryptography;
using System.Text;
using Cbt.Application.Abstractions;
using Cbt.Application.Options;
using Microsoft.Extensions.Options;

namespace Cbt.Infrastructure.Services;

public sealed class MobileNormalizer(IOptions<AppSettings> options) : IMobileNormalizer
{
    public string Normalize(string mobileNumber)
    {
        var digits = new string(mobileNumber.Where(char.IsDigit).ToArray());
        var country = options.Value.MobileNumber.DefaultCountryCode.TrimStart('+');

        if (digits.StartsWith(country, StringComparison.Ordinal))
            return "+" + digits;

        if (digits.StartsWith('0'))
            digits = digits[1..];

        return options.Value.MobileNumber.DefaultCountryCode + digits;
    }
}

public sealed class SessionTokenService : ISessionTokenService
{
    public (string PlainToken, string Hash) CreateToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        var plain = Convert.ToBase64String(bytes);
        return (plain, HashToken(plain));
    }

    public string HashToken(string plainToken)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plainToken));
        return Convert.ToHexString(bytes);
    }
}

public sealed class MockOtpSender : IOtpSender
{
    public Task SendAsync(string destination, string channel, string code, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}
