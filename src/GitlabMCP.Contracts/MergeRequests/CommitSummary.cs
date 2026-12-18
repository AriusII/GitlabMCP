namespace GitlabMCP.Contracts.MergeRequests;

public sealed record CommitSummary(
    string Sha,
    string? ShortId,
    string? Title,
    string? AuthorName,
    DateTimeOffset? AuthoredDate,
    string? WebUrl);