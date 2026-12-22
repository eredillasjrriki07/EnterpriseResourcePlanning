namespace MasterData.Application.Common;

public static class RequestGuard
{
    // JSON can carry a number that is not a member of the enum. Never let one reach the database.
    public static TEnum Defined<TEnum>(TEnum value, string field) where TEnum : struct, Enum =>
        Enum.IsDefined(value)
            ? value
            : throw ValidationException.ForField(
                field, $"Allowed values: {string.Join(", ", Enum.GetNames<TEnum>())}.");
}
