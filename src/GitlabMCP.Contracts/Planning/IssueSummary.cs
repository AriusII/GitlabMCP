namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Planning-domain projection of <c>GitLab.Client.Models.GitLabIssue</c> — the handful of fields a
///     planning caller needs, never the 45-property library DTO. Every string here is GitLab-authored, so
///     every tool returning it (directly or nested in a list result) wraps via <c>GitLabContent</c>.
/// </summary>
public sealed record IssueSummary(
    long Iid,
    string? Title,
    string? State,
    string? Author,
    IReadOnlyList<string> Labels,
    string? MilestoneTitle,
    int? Weight,
    string? Severity,
    bool? Confidential,
    DateTimeOffset? UpdatedAt,
    string? WebUrl);