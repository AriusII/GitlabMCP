namespace GitlabMCP.Contracts.People;

public sealed record ResourceAccessTokenSummary(
    long Id,
    string? Name,
    string? Description,
    bool? Active,
    bool? Revoked,
    IReadOnlyList<string> Scopes,
    int? AccessLevel,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ExpiresAt,
    DateTimeOffset? LastUsedAt);