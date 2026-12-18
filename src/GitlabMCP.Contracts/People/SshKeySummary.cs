namespace GitlabMCP.Contracts.People;

/// <summary>
///     <see cref="Owner" /> is populated only when the key came from
///     <c>ISshKeysClient.GetByIdAsync</c> (the instance-wide admin lookup, which is the only endpoint that
///     returns the owner alongside the key) — every other endpoint leaves it null.
/// </summary>
public sealed record SshKeySummary(
    long Id,
    string? Title,
    string? Key,
    string? UsageType,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ExpiresAt,
    DateTimeOffset? LastUsedAt,
    EnterpriseUserSummary? Owner = null);