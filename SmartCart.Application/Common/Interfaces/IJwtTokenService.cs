namespace SmartCart.Application.Common.Interfaces;

public interface IJwtTokenService
{
    (string accessToken, string refreshToken) GenerateTokens(string userId, string? phoneNumber = null, string? storeId = null);
    bool ValidateAccessToken(string token);
    bool ValidateRefreshToken(string token);
    string? GetUserIdFromToken(string token);
}
