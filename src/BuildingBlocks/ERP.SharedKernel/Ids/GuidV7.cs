namespace ERP.SharedKernel.Ids;

public static class GuidV7
{
    // Time-ordered GUIDs: index-friendly, unlike random v4.
    public static Guid New() => Guid.CreateVersion7();
}