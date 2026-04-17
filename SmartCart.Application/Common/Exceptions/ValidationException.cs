namespace SmartCart.Application.Common.Exceptions;

public class AppValidationException : ApplicationException
{
    public Dictionary<string, string[]> Errors { get; set; }

    public AppValidationException(string message, Dictionary<string, string[]>? errors = null)
        : base(message, "VALIDATION_FAILED")
    {
        Errors = errors ?? new Dictionary<string, string[]>();
    }
}
