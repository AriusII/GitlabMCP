namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabSemanticCodeSearchMatch</c>. <see cref="SnippetRanges" />
///     carries repository source code — GitLab-hosted, author-controlled text — so every tool returning this
///     wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record SemanticCodeSearchMatchSummary(
    string? Path,
    string? BlobId,
    string? FileUrl,
    double? Score,
    IReadOnlyList<SemanticCodeSnippetRangeSummary> SnippetRanges);