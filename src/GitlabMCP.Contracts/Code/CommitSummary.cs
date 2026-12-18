namespace GitlabMCP.Contracts.Code;

/// <summary>
///     Commit metadata as returned by <c>gitlab_list_commits</c>, <c>gitlab_create_commit</c>,
///     <c>gitlab_cherry_pick_commit</c>, <c>gitlab_revert_commit</c>, and the commit/diff lists inside
///     <c>gitlab_compare_refs</c>. Trailers/stats/pipeline are omitted — see
///     <see cref="CommitDetailSummary" /> when line-change stats are actually wanted.
/// </summary>
public sealed record CommitSummary(
    string? Id,
    string? ShortId,
    string? Title,
    string? Message,
    string? AuthorName,
    string? AuthorEmail,
    DateTimeOffset? AuthoredDate,
    string? WebUrl,
    IReadOnlyList<string> ParentIds);