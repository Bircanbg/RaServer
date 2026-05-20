namespace RiskAlgo.SharedKernel.Abstractions;

public interface ISoftDeleteEntity : IAuditableEntity
{
    bool IsDeleted { get; }
    DateTimeOffset? DeletedAt { get; }
    string? DeletedBy { get; }

    void Delete(string deletedBy);
    void Restore();
}