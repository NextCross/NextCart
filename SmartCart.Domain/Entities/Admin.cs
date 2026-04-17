using SmartCart.Domain.Entities.Common;
using SmartCart.Domain.Enums;

namespace SmartCart.Domain.Entities;

public class Admin : AuditableEntity
{
    public string StoreId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public AdminRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }

    public virtual Store Store { get; set; } = null!;
}
