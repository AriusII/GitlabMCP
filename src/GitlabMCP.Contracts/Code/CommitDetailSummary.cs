namespace GitlabMCP.Contracts.Code;

/// <summary>Full detail for <c>gitlab_get_commit</c>, including the line-change stats <see cref="CommitSummary" /> omits.</summary>
public sealed record CommitDetailSummary(
    string? Id,
    string? ShortId,
    string? Title,
    string? Message,
    string? AuthorName,
    string? AuthorEmail,
    DateTimeOffset? AuthoredDate,
    string? CommitterName,
    string? CommitterEmail,
    DateTimeOffset? CommittedDate,
    string? WebUrl,
    IReadOnlyList<string> ParentIds,
    int? Additions,
    int? Deletions,
    int? Total,
    string? Status);