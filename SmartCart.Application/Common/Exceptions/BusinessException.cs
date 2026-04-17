namespace SmartCart.Application.Common.Exceptions;

public class BusinessException : ApplicationException
{
    public BusinessException(string message, string? code = null)
        : base(message, code ?? "BUSINESS_RULE_VIOLATION")
    {
    }
}
