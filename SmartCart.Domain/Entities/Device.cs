using SmartCart.Domain.Entities.Common;

namespace SmartCart.Domain.Entities;

public class Device : AuditableEntity
{
    public string StoreId { get; set; } = null!;
    public string Type { get; set; } = null!;
    public string Code { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime? LastSeenAt { get; set; }

    public virtual Store Store { get; set; } = null!;
}
