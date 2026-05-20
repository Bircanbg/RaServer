using RiskAlgo.SharedKernel.Abstractions;

namespace RiskAlgo.SharedKernel.Domain;

public abstract class AuditableEntity<TKey> : EntityBase<TKey>, IAuditableEntity
    where TKey : notnull, IEquatable<TKey>
{
    public DateTimeOffset CreatedAt { get; protected set; }
    public DateTimeOffset? UpdatedAt { get; protected set; }
    public string? CreatedBy { get; protected set; }
    public string? UpdatedBy { get; protected set; }
}