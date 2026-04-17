using SmartCart.Domain.Entities.Common;

namespace SmartCart.Domain.Entities;

public class User : AuditableEntity
{
    public string StoreId { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string PhoneNumberNormalized { get; set; } = null!;
    public bool IsVerified { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }

    public virtual Store Store { get; set; } = null!;
    public virtual ICollection<UserSession> Sessions { get; set; } = new List<UserSession>();
    public virtual ICollection<CartTransaction> Transactions { get; set; } = new List<CartTransaction>();
    public virtual ICollection<ReturnToken> ReturnTokens { get; set; } = new List<ReturnToken>();
    public virtual ICollection<OtpRequest> OtpRequests { get; set; } = new List<OtpRequest>();
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
