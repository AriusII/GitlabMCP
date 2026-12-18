namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabMergeRequest</c> as returned by <c>ISearchClient</c>'s
///     merge request search. Title/SourceBranch/TargetBranch/AuthorUsername are GitLab-authored, so every
///     tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record SearchMergeRequestSummary(
    long Iid,
    long? ProjectId,
    string? Title,
    string? State,
    string? SourceBranch,
    string? TargetBranch,
    string? AuthorUsername,
    string? WebUrl);