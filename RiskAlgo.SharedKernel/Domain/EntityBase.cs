using RiskAlgo.SharedKernel.Abstractions;
using RiskAlgo.SharedKernel.Events;

namespace RiskAlgo.SharedKernel.Domain;

public abstract class EntityBase<TKey> : IEntity<TKey>, IEquatable<EntityBase<TKey>>
    where TKey : notnull, IEquatable<TKey>
{
    public TKey Id { get; init; } = default!;

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents() => _domainEvents.Clear();

    #region Equality (DDD Identity)

    public bool Equals(EntityBase<TKey>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (GetType() != other.GetType()) return false;

        return Id.Equals(other.Id);
    }

    public override bool Equals(object? obj) => Equals(obj as EntityBase<TKey>);

    public override int GetHashCode()
    {
        // Farklı entity tiplerinin aynı Id'ye sahip olma ihtimaline karşı tipi de combine et
        return HashCode.Combine(GetType(), Id);
    }

    public static bool operator ==(EntityBase<TKey>? left, EntityBase<TKey>? right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(EntityBase<TKey>? left, EntityBase<TKey>? right) => !(left == right);

    #endregion
}