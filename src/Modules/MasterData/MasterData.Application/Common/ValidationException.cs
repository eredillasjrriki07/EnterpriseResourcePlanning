using ERP.SharedKernel.Primitives;

namespace MasterData.Application.Common;

// MasterDataExceptionHandler (MasterData.Api) answers 400 with the per-field Errors. It is also a
// DomainException, so without that handler the answer is still a 400, only without the fields.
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
