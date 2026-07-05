namespace Cbt.Application.Validation;

public interface ICustomerIdentifierValidator
{
    bool IsValid(string identifier);
    string Normalize(string identifier);
}
