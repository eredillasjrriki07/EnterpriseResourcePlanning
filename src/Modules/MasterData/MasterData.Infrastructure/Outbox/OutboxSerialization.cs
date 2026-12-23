using System.Text.Json;
using System.Text.Json.Serialization;

namespace MasterData.Infrastructure.Outbox;

internal static class OutboxSerialization
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    // "Namespace.Type, Assembly". The assembly version is left out, so stored messages
    // can still be read after the application is updated.
    public static string TypeName(Type type) =>
        $"{type.FullName}, {type.Assembly.GetName().Name}";
}
