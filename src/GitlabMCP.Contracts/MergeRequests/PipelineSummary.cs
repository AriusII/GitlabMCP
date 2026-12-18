namespace GitlabMCP.Contracts.MergeRequests;

public sealed record PipelineSummary(
    long Id,
    long? Iid,
    string? Status,
    string? Ref,
    string? Sha,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    string? WebUrl);