namespace SmartCart.Application.Common.Interfaces;

public interface ICurrentUserService
{
    string? UserId { get; }
    string? PhoneNumber { get; }
    string? StoreId { get; }
    string? AdminId { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
}
