namespace GitlabMCP.Contracts.Infra;

public sealed record AlertMetricImageSummary(
    long Id,
    DateTimeOffset? CreatedAt,
    string? Filename,
    string? FilePath,
    string? Url,
    string? Caption);