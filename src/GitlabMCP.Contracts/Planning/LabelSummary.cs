namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Shared shape for both <c>GitLabLabel</c> (project-scoped) and <c>GitLabGroupLabel</c>
///     (group-scoped) — the two DTOs differ only in that a project label carries <see cref="Priority" /> and
///     an <c>IsProjectLabel</c> flag this record doesn't need. <see cref="Priority" /> is always null for a
///     group label.
/// </summary>
public sealed record LabelSummary(
    long Id,
    string? Name,
    string? Color,
    string? TextColor,
    string? Description,
    bool? Archived,
    int? Priority,
    int? OpenIssuesCount,
    int? ClosedIssuesCount,
    int? OpenMergeRequestsCount,
    bool? Subscribed);