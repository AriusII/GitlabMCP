namespace GitlabMCP.Contracts.MergeRequests;

/// <summary>
///     Compact per-merge-request projection for list results. Every string here is GitLab-authored — tools returning
///     it wrap via <see cref="GitLabContent" />.
/// </summary>
public sealed record MergeRequestSummary(
    long Iid,
    string? Title,
    string? State,
    string? SourceBranch,
    string? TargetBranch,
    string? Author,
    IReadOnlyList<string> Labels,
    bool? Draft,
    string? MergeStatus,
    DateTimeOffset? UpdatedAt,
    string? WebUrl);