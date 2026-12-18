namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     <c>Details</c> (a raw, per-event-type property bag) is deliberately not projected -- see this file's
///     header comment.
/// </summary>
public sealed record AuditEventSummary(
    long Id,
    long? AuthorId,
    long? EntityId,
    string? EntityType,
    string? EventName,
    DateTimeOffset? CreatedAt);