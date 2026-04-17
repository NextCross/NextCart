using SmartCart.Domain.Entities.Common;
using SmartCart.Domain.Enums;

namespace SmartCart.Domain.Entities;

public class CartTransaction : AuditableEntity
{
    public string StoreId { get; set; } = null!;
    public string CartId { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public TransactionStatus Status { get; set; } = TransactionStatus.Active;
    public DateTime BorrowedAt { get; set; }
    public DateTime? ExpectedReturnAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string BorrowMethod { get; set; } = "scan";
    public string? ReturnMethod { get; set; }
    public string? CreatedByStaffId { get; set; }
    public string? ClosedByStaffId { get; set; }
    public string? Notes { get; set; }

    public virtual Store Store { get; set; } = null!;
    public virtual Cart Cart { get; set; } = null!;
    public virtual User User { get; set; } = null!;
    public virtual ICollection<ReturnToken> ReturnTokens { get; set; } = new List<ReturnToken>();
}
