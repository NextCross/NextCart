using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using SmartCart.Application.Common.Interfaces;
using System.Text;

namespace SmartCart.Infrastructure.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly string _accessTokenSecret;
    private readonly string _refreshTokenSecret;
    private readonly int _accessTokenExpiryMinutes;
    private readonly int _refreshTokenExpiryDays;

    public JwtTokenService()
    {
        _accessTokenSecret = Environment.GetEnvironmentVariable("JWT_ACCESS_SECRET")
            ?? "your-super-secret-access-key-change-in-production-12345";
        _refreshTokenSecret = Environment.GetEnvironmentVariable("JWT_REFRESH_SECRET")
            ?? "your-super-secret-refresh-key-change-in-production-12345";
        _accessTokenExpiryMinutes = 15;
        _refreshTokenExpiryDays = 7;
    }

    public (string accessToken, string refreshToken) GenerateTokens(string userId, string? phoneNumber = null, string? storeId = null)
    {
        var accessToken = GenerateToken(userId, phoneNumber, storeId, _accessTokenExpiryMinutes, _accessTokenSecret);
        var refreshToken = GenerateToken(userId, phoneNumber, storeId, _refreshTokenExpiryDays * 24 * 60, _refreshTokenSecret);

        return (accessToken, refreshToken);
    }

    public bool ValidateAccessToken(string token)
    {
        return ValidateToken(token, _accessTokenSecret);
    }

    public bool ValidateRefreshToken(string token)
    {
        return ValidateToken(token, _refreshTokenSecret);
    }

    public string? GetUserIdFromToken(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadToken(token) as JwtSecurityToken;
            return jwtToken?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        }
        catch
        {
            return null;
        }
    }

    private string GenerateToken(string userId, string? phoneNumber, string? storeId, int expiryMinutes, string secret)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(secret);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (!string.IsNullOrEmpty(phoneNumber))
            claims.Add(new Claim(ClaimTypes.MobilePhone, phoneNumber));

        if (!string.IsNullOrEmpty(storeId))
            claims.Add(new Claim("storeId", storeId));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(expiryMinutes),
            Issuer = "SmartCart",
            Audience = "SmartCart",
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private bool ValidateToken(string token, string secret)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(secret);

            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = "SmartCart",
                ValidateAudience = true,
                ValidAudience = "SmartCart",
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return true;
        }
        catch
        {
            return false;
        }
    }
}
