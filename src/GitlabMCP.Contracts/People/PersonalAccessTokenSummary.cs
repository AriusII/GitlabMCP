namespace GitlabMCP.Contracts.People;

public sealed record PersonalAccessTokenSummary(
    long Id,
    string? Name,
    string? Description,
    bool? Active,
    bool? Revoked,
    IReadOnlyList<string> Scopes,
    long? UserId,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ExpiresAt,
    DateTimeOffset? LastUsedAt);