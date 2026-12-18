namespace GitlabMCP.Contracts.People;

/// <summary>
///     The other deliberate secret exception: creating a project/group access token is the only moment
///     GitLab discloses its plaintext.
/// </summary>
public sealed record ResourceAccessTokenCreated(
    long Id,
    string? Name,
    string Token,
    IReadOnlyList<string> Scopes,
    int? AccessLevel,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ExpiresAt);