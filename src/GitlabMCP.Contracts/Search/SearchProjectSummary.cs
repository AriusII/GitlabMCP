namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabProject</c> as returned by <c>ISearchClient</c>'s project
///     search. Name/PathWithNamespace/Description are GitLab-authored, so every tool returning this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record SearchProjectSummary(
    long Id,
    string? Name,
    string? PathWithNamespace,
    string? Description,
    string? Visibility,
    string? WebUrl);