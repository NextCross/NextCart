using Microsoft.Extensions.Caching.Memory;

namespace SmartCart.Infrastructure.Services;

public class OtpService
{
    private readonly IMemoryCache _cache;
    private static readonly TimeSpan Expiration = TimeSpan.FromMinutes(5);

    public OtpService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public string GenerateOtp()
    {
        var bytes = new byte[4];
        System.Security.Cryptography.RandomNumberGenerator.Fill(bytes);
        var number = Math.Abs(BitConverter.ToInt32(bytes, 0)) % 900000 + 100000;
        return number.ToString();
    }

    public void StoreOtp(string identifier, string otp)
    {
        var key = $"otp_{identifier}";
        _cache.Set(key, otp, Expiration);
    }

    public bool VerifyOtp(string identifier, string otp)
    {
        var key = $"otp_{identifier}";

        if (!_cache.TryGetValue(key, out string? storedOtp))
            return false;

        if (storedOtp != otp)
            return false;

        _cache.Remove(key);
        return true;
    }
}
