namespace GitlabMCP.Contracts.People;

/// <summary>
///     The fifth deliberate secret exception: creating a personal access token is the only moment GitLab
///     discloses its plaintext.
/// </summary>
public sealed record PersonalAccessTokenCreated(
    long Id,
    string? Name,
    string Token,
    IReadOnlyList<string> Scopes,
    long? UserId,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ExpiresAt);