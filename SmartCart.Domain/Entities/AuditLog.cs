using SmartCart.Domain.Enums;

namespace SmartCart.Domain.Entities;

public class AuditLog
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string StoreId { get; set; } = null!;
    public ActorType ActorType { get; set; }
    public string? ActorId { get; set; }
    public string Action { get; set; } = null!;
    public string EntityType { get; set; } = null!;
    public string? EntityId { get; set; }
    public string? MetadataJson { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual Store Store { get; set; } = null!;
}
