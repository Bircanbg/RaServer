namespace RiskAlgo.SharedKernel.Events;


/// <summary>
/// Aynı Bounded Context içinde yan etkileri tetikleyen olaylar.
/// Wolverine handler'ları tarafından consume edilir.
/// </summary>
public interface IDomainEvent
{
    Guid EventId { get; init; }
    DateTimeOffset OccurredOn { get; init; }
}