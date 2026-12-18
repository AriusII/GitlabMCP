namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabSemanticCodeSearchResult</c> — one ranked result set, not
///     a paginated stream (<c>SearchProjectSemanticCodeAsync</c> returns <c>Task&lt;T&gt;</c>, not
///     <c>IAsyncEnumerable&lt;T&gt;</c> — one of gitlab-client-navigation's documented streaming false
///     positives), so <see cref="Results" /> is capped defensively rather than paged and <see cref="Truncated" />
///     reports whether the cap was hit.
/// </summary>
public sealed record SemanticCodeSearchSummary(
    string? Confidence,
    IReadOnlyList<SemanticCodeSearchMatchSummary> Results,
    bool Truncated);