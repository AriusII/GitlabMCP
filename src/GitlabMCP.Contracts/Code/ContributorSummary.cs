namespace GitlabMCP.Contracts.Code;

/// <summary>
///     Per-author commit metrics. <c>Email</c> is a git commit identity (as it appears in commit history),
///     not <c>GitLabUser.Email</c> — the same category as <see cref="CommitSummary.AuthorEmail" />, already
///     public within the repository's own commit log, not the banned account-PII field.
/// </summary>
public sealed record ContributorSummary(
    string? Name,
    string? Email,
    int? Commits,
    int? Additions,
    int? Deletions);