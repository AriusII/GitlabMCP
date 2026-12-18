namespace GitlabMCP.Contracts.Infra;

public sealed record AttestationSummary(
    long Id,
    long? Iid,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    DateTimeOffset? ExpireAt,
    long? ProjectId,
    long? BuildId,
    string? Status,
    string? PredicateKind,
    string? PredicateType,
    string? SubjectDigest,
    string? DownloadUrl);