using RiskAlgo.SharedKernel.Abstractions;

namespace RiskAlgo.SharedKernel.Domain;


/// <summary>
/// int PK + Audit + Soft-Delete + AggregateRoot.
/// Id'yi EF Core veya application katmanı set eder.
/// </summary>
public abstract class AuditableIntEntity : AuditableSoftDeleteEntity<int>, IAggregateRoot { }