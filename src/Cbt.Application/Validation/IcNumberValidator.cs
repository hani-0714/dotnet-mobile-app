namespace Cbt.Application.Validation;

public sealed class IcNumberValidator : ICustomerIdentifierValidator
{
    public bool IsValid(string identifier)
    {
        var digits = new string(Normalize(identifier).Where(char.IsDigit).ToArray());
        return digits.Length == 12;
    }

    public string Normalize(string identifier)
    {
        return identifier.Replace(" ", string.Empty).Replace("-", string.Empty);
    }
}
