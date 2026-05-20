using RiskAlgo.SharedKernel.Abstractions;

namespace RiskAlgo.SharedKernel.Domain;

/// <summary>
/// En yaygın kullanılan base: Guid PK + Audit + Soft-Delete + AggregateRoot.
/// </summary>
public abstract class AuditableGuidEntity : AuditableSoftDeleteEntity<Guid>, IAggregateRoot
{
    protected AuditableGuidEntity() => Id = Guid.CreateVersion7();
}