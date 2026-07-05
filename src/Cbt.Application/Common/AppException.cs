namespace Cbt.Application.Common;

public class AppException : Exception
{
    public AppException(string code, string message, int statusCode)
        : base(message)
    {
        Code = code;
        StatusCode = statusCode;
    }

    public string Code { get; }
    public int StatusCode { get; }
    public object? Extensions { get; init; }
}
