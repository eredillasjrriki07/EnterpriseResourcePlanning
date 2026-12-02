
namespace Identity.Application.Common;

public sealed class ValidationException(IReadOnlyDictionary<string, string[]> errors) : Exception("One or more validation errors occurred.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;

    public static ValidationException ForField(string field, params string[] messages) =>
        new(new Dictionary<string, string[]> { [field] = messages });
}
