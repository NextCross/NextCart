using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SmartCart.Application.Common.Interfaces;

namespace SmartCart.Infrastructure.Services;

public class ReturnTokenService : IReturnTokenService
{
    private readonly string _secret;

    public ReturnTokenService()
    {
        _secret = Environment.GetEnvironmentVariable("RETURN_TOKEN_SECRET")
            ?? "return-token-secret-key-change-in-production";
    }

    public string GenerateReturnToken(string transactionId, string userId, int expirySeconds = 60)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_secret);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new("transactionId", transactionId),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddSeconds(expirySeconds),
            Issuer = "SmartCart",
            Audience = "SmartCart",
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public bool VerifyReturnToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_secret);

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

    public (string transactionId, string userId)? GetReturnTokenPayload(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtToken = tokenHandler.ReadToken(token) as JwtSecurityToken;

            var transactionId = jwtToken?.Claims.FirstOrDefault(c => c.Type == "transactionId")?.Value;
            var userId = jwtToken?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(transactionId) && !string.IsNullOrEmpty(userId))
                return (transactionId, userId);

            return null;
        }
        catch
        {
            return null;
        }
    }
}
