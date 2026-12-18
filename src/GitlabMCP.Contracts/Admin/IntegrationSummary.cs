namespace GitlabMCP.Contracts.Admin;

public sealed record IntegrationSummary(
    long Id,
    string? Title,
    string? Slug,
    bool? Active,
    bool? Inherited,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt);