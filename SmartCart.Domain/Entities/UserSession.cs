using SmartCart.Domain.Entities.Common;

namespace SmartCart.Domain.Entities;

public class UserSession : AuditableEntity
{
    public string UserId { get; set; } = null!;
    public string RefreshTokenHash { get; set; } = null!;
    public string? DeviceType { get; set; }
    public string? UserAgent { get; set; }
    public string? IpAddress { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
