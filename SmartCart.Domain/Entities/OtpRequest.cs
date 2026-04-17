using SmartCart.Domain.Entities.Common;
using SmartCart.Domain.Enums;

namespace SmartCart.Domain.Entities;

public class OtpRequest : AuditableEntity
{
    public string PhoneNumberNormalized { get; set; } = null!;
    public string CodeHash { get; set; } = null!;
    public string Purpose { get; set; } = "login";
    public OtpStatus Status { get; set; } = OtpStatus.Pending;
    public int AttemptsCount { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? VerifiedAt { get; set; }

    public string? UserId { get; set; }
    public virtual User? User { get; set; }
}
