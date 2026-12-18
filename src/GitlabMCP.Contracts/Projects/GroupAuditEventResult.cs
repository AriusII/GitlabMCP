namespace GitlabMCP.Contracts.Projects;

/// <summary>
///     <see cref="DetailsJson" /> is the audit event's free-form <c>Details</c> payload, re-serialized to
///     a JSON string — it is GitLab-authored (it can embed label/branch/user-chosen names) and is
///     wrapped like every other string field here, never returned as a raw untyped JsonElement.
/// </summary>
public sealed record GroupAuditEventResult(
    long Id,
    long? AuthorId,
    long? EntityId,
    string? EntityType,
    string? EventName,
    string? DetailsJson,
    DateTimeOffset? CreatedAt);