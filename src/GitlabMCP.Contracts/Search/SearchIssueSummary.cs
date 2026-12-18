namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabIssue</c> as returned by <c>ISearchClient</c>'s issue
///     search. Title/Labels/AuthorUsername are GitLab-authored, so every tool returning this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record SearchIssueSummary(
    long Iid,
    long? ProjectId,
    string? Title,
    string? State,
    string? AuthorUsername,
    IReadOnlyList<string> Labels,
    string? WebUrl);