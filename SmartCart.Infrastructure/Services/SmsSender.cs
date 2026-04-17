using SmartCart.Application.Common.Interfaces;

namespace SmartCart.Infrastructure.Services;

public class SmsSender : ISmsSender
{
    public async Task<bool> SendSmsAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        await Task.Delay(100, cancellationToken);

        System.Diagnostics.Debug.WriteLine($"SMS to {phoneNumber}: {message}");

        return true;
    }
}
