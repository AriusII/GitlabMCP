namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabCommit</c> as returned by <c>ISearchClient</c>'s commit
///     search. Title/AuthorName are GitLab-authored commit metadata, so every tool returning this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record SearchCommitSummary(
    string? Id,
    string? ShortId,
    string? Title,
    string? AuthorName,
    DateTimeOffset? AuthoredDate,
    string? WebUrl);