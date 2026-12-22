using ERP.SharedKernel.Primitives;

namespace MasterData.Application.Common;

// A DomainException, so the global exception handler already answers 400 with "validation.failed".
// The per-field Errors need their own case in that handler when MasterData.Api is added.
public sealed class ValidationException(IReadOnlyDictionary<string, string[]> errors)
    : DomainException(
        "validation.failed",
        string.Join(" ", errors.SelectMany(error => error.Value)),
        DomainErrorKind.Validation)
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;

    public static ValidationException ForField(string field, params string[] messages) =>
        new(new Dictionary<string, string[]> { [field] = messages });
}
