using Newtonsoft.Json;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly IRepository<AuditLog, string> _auditRepository;

    public AuditService(IRepository<AuditLog, string> auditRepository)
    {
        _auditRepository = auditRepository;
    }

    public async Task LogActionAsync(
        string storeId,
        ActorType actorType,
        string? actorId,
        string action,
        string entityType,
        string? entityId,
        string? metadata = null,
        CancellationToken cancellationToken = default)
    {
        var auditLog = new AuditLog
        {
            Id = Guid.NewGuid().ToString(),
            StoreId = storeId,
            ActorType = actorType,
            ActorId = actorId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            MetadataJson = metadata,
            CreatedAt = DateTime.UtcNow
        };

        await _auditRepository.CreateAsync(auditLog, cancellationToken);
    }
}
