using RiskAlgo.SharedKernel.Abstractions;
using RiskAlgo.SharedKernel.Events;

namespace RiskAlgo.SharedKernel.Domain;

public abstract class AuditableSoftDeleteEntity<TKey> : AuditableEntity<TKey>, ISoftDeleteEntity
    where TKey : notnull, IEquatable<TKey>
{
    public bool IsDeleted { get; private set; }
    public DateTimeOffset? DeletedAt { get; protected set; }
    public string? DeletedBy { get; protected set; }

    public void Delete(string deletedBy)
    {
        if (IsDeleted) return;

        IsDeleted = true;
        DeletedAt = DateTimeOffset.UtcNow;
        DeletedBy = deletedBy;
        RaiseDomainEvent(new EntitySoftDeletedDomainEvent<TKey>(Id, deletedBy));
    }

    public void Restore()
    {
        if (!IsDeleted) return;

        IsDeleted = false;
        DeletedAt = null;
        DeletedBy = null;
    }
}

public sealed record EntitySoftDeletedDomainEvent<TKey>(TKey EntityId, string DeletedBy) : IDomainEvent
{
    public Guid EventId { get; init; } = Guid.CreateVersion7();
    public DateTimeOffset OccurredOn { get; init; } = DateTimeOffset.UtcNow;
}
