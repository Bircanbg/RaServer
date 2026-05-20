namespace RiskAlgo.SharedKernel.Events;

/// <summary>
/// Farklı servisler / Bounded Context'ler arası iletişim olayları.
/// Domain katmanında üretilmez; Application katmanındaki 
/// domain event handler'ları tarafından üretilir (Cascading Messages).
/// </summary>
public interface IIntegrationEvent
{
    Guid EventId { get; init; }
    DateTimeOffset OccurredOn { get; init; }
}