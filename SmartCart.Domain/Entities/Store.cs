using SmartCart.Domain.Entities.Common;

namespace SmartCart.Domain.Entities;

public class Store : AuditableEntity
{
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
    public virtual ICollection<User> Users { get; set; } = new List<User>();
    public virtual ICollection<CartTransaction> Transactions { get; set; } = new List<CartTransaction>();
    public virtual ICollection<Admin> Admins { get; set; } = new List<Admin>();
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
