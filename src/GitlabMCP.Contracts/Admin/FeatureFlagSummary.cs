namespace GitlabMCP.Contracts.Admin;

public sealed record FeatureFlagSummary(
    string? Name,
    string? Description,
    bool? Active,
    string? Version,
    IReadOnlyList<string> StrategyNames,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt);