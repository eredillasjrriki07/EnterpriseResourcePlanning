using Identity.Domain.Users;

namespace Identity.Api.Controllers;

public sealed class UserSearchQuery
{
    public string? Text { get; set; }
    public UserStatus? Status { get; set; }
    public Guid? RoleId { get; set; }
    public string? SortBy { get; set; }
    public bool Descending { get; set; }
    public int? Page { get; set; }
    public int? Size { get; set; }
}

public sealed class RoleSearchQuery
{
    public string? Text { get; set; }
    public string? SortBy { get; set; }
    public bool Descending { get; set; }
    public int? Page { get; set; }
    public int? Size { get; set; }
}

public sealed class AuditSearchQuery
{
    public Guid? ActorId { get; set; }
    public Guid? SubjectId { get; set; }
    public string? Action { get; set; }
    public string? Outcome { get; set; }
    public string? Text { get; set; }
    public DateTimeOffset? From { get; set; }
    public DateTimeOffset? To { get; set; }
    public bool Descending { get; set; } = true;   // newest first
    public int? Page { get; set; }
    public int? Size { get; set; }
}