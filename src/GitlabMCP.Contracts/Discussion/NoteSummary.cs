namespace GitlabMCP.Contracts.Discussion;

/// <summary>
///     Notes, discussions and reactions projection records. Every string here can originate from GitLab
///     (comment bodies, usernames, emoji names, event titles, rendered markdown, suggestion diff content) —
///     every tool returning one of these wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record NoteSummary(
    long Id,
    string? Body,
    string? AuthorUsername,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    bool? System,
    bool? Resolvable,
    bool? Resolved,
    bool? Internal);