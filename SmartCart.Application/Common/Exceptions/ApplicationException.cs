namespace SmartCart.Application.Common.Exceptions;

public class ApplicationException : Exception
{
    public string? Code { get; set; }
    public new object? Data { get; set; }

    public ApplicationException(string message, string? code = null, object? data = null) : base(message)
    {
        Code = code;
        Data = data;
    }
}
