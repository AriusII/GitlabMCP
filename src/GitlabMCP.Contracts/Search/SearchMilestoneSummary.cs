namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabMilestone</c> as returned by <c>ISearchClient</c>'s
///     milestone search. Title/Description are GitLab-authored, so every tool returning this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record SearchMilestoneSummary(
    long Id,
    long Iid,
    string? Title,
    string? Description,
    string? State,
    string? WebUrl);