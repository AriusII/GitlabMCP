namespace GitlabMCP.Contracts.People;

/// <summary>
///     The one deliberate exception to the no-secrets rule: minting an impersonation token has no purpose
///     unless the plaintext reaches the caller, and GitLab discloses it exactly once, on this response.
/// </summary>
public sealed record ImpersonationTokenCreated(
    long Id,
    string? Name,
    string Token,
    IReadOnlyList<string> Scopes,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ExpiresAt);