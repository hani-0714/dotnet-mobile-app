namespace Cbt.Application.Helpers;

public static class MaskingHelper
{
    public static string MaskPhone(string phone)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        if (digits.Length < 4) return "•• •• •• ••••";
        return $"•• •• •• {digits[^4..]}";
    }

    public static string MaskEmail(string email)
    {
        var at = email.IndexOf('@');
        if (at <= 1) return "•••@email.com";
        return $"{email[0]}{email[1]}•••{email[at..]}";
    }
}
