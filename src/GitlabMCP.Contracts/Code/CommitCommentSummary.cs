namespace GitlabMCP.Contracts.Code;

/// <summary>
///     Repository/commit projection records (domain "code"). Every string here is GitLab-authored —
///     commit messages, author names, branch/tag names, status descriptions — so every tool returning one of
///     these wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record CommitCommentSummary(
    string? Note,
    string? Path,
    int? Line,
    string? LineType,
    string? AuthorUsername,
    DateTimeOffset? CreatedAt);