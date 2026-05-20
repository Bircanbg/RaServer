namespace RiskAlgo.SharedKernel.Exceptions;

/// <summary>
/// Domain kurallarının ihlali durumunda fırlatılır.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
    public DomainException(string message, Exception inner) : base(message, inner) { }
}