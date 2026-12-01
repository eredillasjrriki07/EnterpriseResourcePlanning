namespace ERP.SharedKernel.Primitives;

// Carries the stable error code from the spec's error contract (e.g. "identity.email_taken").
// The global exception handler maps Code + Kind to a ProblemDetails response.
public enum DomainErrorKind { Validation, NotFound, Conflict, Forbidden }

public class DomainException(string code, string message, DomainErrorKind kind = DomainErrorKind.Conflict)
    : Exception(message)
{
    public string Code { get; } = code;
    public DomainErrorKind Kind { get; } = kind;
}
