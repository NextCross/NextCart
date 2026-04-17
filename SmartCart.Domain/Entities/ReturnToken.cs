using SmartCart.Domain.Entities.Common;
using SmartCart.Domain.Enums;

namespace SmartCart.Domain.Entities;

public class ReturnToken : AuditableEntity
{
    public string TransactionId { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public string TokenHash { get; set; } = null!;
    public string Jti { get; set; } = null!;
    public ReturnTokenStatus Status { get; set; } = ReturnTokenStatus.Active;
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }

    public virtual CartTransaction Transaction { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
