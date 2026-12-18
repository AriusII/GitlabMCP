namespace GitlabMCP.Contracts.People;

/// <summary>
///     <c>GitLabGroupManagedSshKey</c> (the shape <c>IGroupCredentialsInventoryClient.ListSshKeysAsync</c>
///     returns) has no <c>Key</c> member at all, unlike the ordinary <see cref="SshKeySummary" /> shape — the
///     group credentials inventory lists the key's metadata for an audit, not its public material.
/// </summary>
public sealed record GroupManagedSshKeySummary(
    long Id,
    string? Title,
    string? UsageType,
    long? UserId,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ExpiresAt,
    DateTimeOffset? LastUsedAt);