using Microsoft.Extensions.Caching.Memory;
using SmartCart.Application.Common.Interfaces;

namespace SmartCart.Infrastructure.Services;

public class OtpService : IOtpService
{
    private readonly IMemoryCache _cache;
    private readonly ISmsSender _smsSender;
    private static readonly TimeSpan Expiration = TimeSpan.FromMinutes(5);

    public OtpService(IMemoryCache cache, ISmsSender smsSender)
    {
        _cache = cache;
        _smsSender = smsSender;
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

    public async Task<string> GenerateAndSendOtpAsync(string phoneNumber, CancellationToken cancellationToken = default)
    {
        var otp = GenerateOtp();
        StoreOtp(phoneNumber, otp);
        await _smsSender.SendSmsAsync(phoneNumber, $"Your OTP code is: {otp}", cancellationToken);
        return otp;
    }

    public async Task<bool> VerifyOtpAsync(string phoneNumber, string code, CancellationToken cancellationToken = default)
    {
        await Task.CompletedTask;
        return VerifyOtp(phoneNumber, code);
    }
}
