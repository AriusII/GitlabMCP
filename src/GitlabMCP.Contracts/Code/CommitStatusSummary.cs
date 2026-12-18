namespace GitlabMCP.Contracts.Code;

public sealed record CommitStatusSummary(
    long Id,
    string? Sha,
    string? Ref,
    string? Status,
    string? Name,
    string? TargetUrl,
    string? Description,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? FinishedAt,
    bool? AllowFailure,
    string? AuthorUsername);