using SmartCart.Domain.Entities.Common;
using SmartCart.Domain.Enums;

namespace SmartCart.Domain.Entities;

public class Cart : AuditableEntity
{
    public string StoreId { get; set; } = null!;
    public string CartCode { get; set; } = null!;
    public string? QrPayloadVersion { get; set; }
    public CartStatus Status { get; set; } = CartStatus.Available;
    public string? Label { get; set; }
    public string? LastKnownTransactionId { get; set; }

    public virtual Store Store { get; set; } = null!;
    public virtual ICollection<CartTransaction> Transactions { get; set; } = new List<CartTransaction>();
}
