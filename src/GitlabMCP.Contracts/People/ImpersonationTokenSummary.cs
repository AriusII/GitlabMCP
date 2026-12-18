namespace GitlabMCP.Contracts.People;

/// <summary>
///     Never carries the plaintext secret — <c>GitLabImpersonationToken</c> (the list/get shape) has no
///     <c>Token</c> member at all; only <c>GitLabImpersonationTokenWithSecret</c> (create) does.
/// </summary>
public sealed record ImpersonationTokenSummary(
    long Id,
    string? Name,
    bool? Active,
    bool? Revoked,
    IReadOnlyList<string> Scopes,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ExpiresAt,
    DateTimeOffset? LastUsedAt);