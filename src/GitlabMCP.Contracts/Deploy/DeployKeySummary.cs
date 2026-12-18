namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Deploy key metadata. Deliberately omits <c>GitLabDeployKey.Key</c> (the raw SSH public key text) —
///     not on CLAUDE.md's closed secret-field list (a deploy key's public key is not a credential by
///     definition), but excluded anyway to keep the payload to what identifies and scopes the key
///     (fingerprint, not the key material itself). Title and the associated project paths are
///     GitLab-authored text, so every tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record DeployKeySummary(
    long Id,
    string? Title,
    string? Fingerprint,
    string? UsageType,
    bool? CanPush,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ExpiresAt,
    string? ProjectWithWriteAccess,
    string? ProjectWithReadonlyAccess);