using SmartCart.Domain.Enums;

namespace SmartCart.Application.Common.Interfaces;

public interface IAuditService
{
    Task LogActionAsync(
        string storeId,
        ActorType actorType,
        string? actorId,
        string action,
        string entityType,
        string? entityId,
        string? metadata = null,
        CancellationToken cancellationToken = default);
}
