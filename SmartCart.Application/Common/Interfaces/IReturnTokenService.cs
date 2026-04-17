namespace SmartCart.Application.Common.Interfaces;

public interface IReturnTokenService
{
    string GenerateReturnToken(string transactionId, string userId, int expirySeconds = 60);
    bool VerifyReturnToken(string token);
    (string transactionId, string userId)? GetReturnTokenPayload(string token);
}
