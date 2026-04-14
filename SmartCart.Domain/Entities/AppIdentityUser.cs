using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;

namespace SmartCart.Domain.Entities;

public class AppIdentityUser 
{
    public string PublicId { get; private set; } = GeneratePublicId();
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }

    public bool IsRefreshTokenValid =>
        RefreshToken is not null &&
        RefreshTokenExpiry.HasValue &&
        RefreshTokenExpiry.Value > DateTime.UtcNow;

    public AppUser AppUser { get; set; } = null!;



    private const int IdLength = 8;

    private static string GeneratePublicId()
    {
        Span<byte> buffer = stackalloc byte[IdLength];
        RandomNumberGenerator.Fill(buffer);

        var chars = new char[IdLength];
        for (int i = 0; i < IdLength; i++)
            chars[i] = (char)('0' + buffer[i] % 10);

        return new string(chars);
    }
}