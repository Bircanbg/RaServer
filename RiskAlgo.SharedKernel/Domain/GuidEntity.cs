namespace RiskAlgo.SharedKernel.Domain;

public abstract class GuidEntity : EntityBase<Guid>
{
    protected GuidEntity() => Id = Guid.CreateVersion7();
}