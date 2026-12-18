namespace GitlabMCP.Contracts.Code;

/// <summary>
///     <see cref="Url" /> is GitLab's own read of the configured remote: GitLab scrubs any embedded
///     basic-auth userinfo to <c>*****:*****</c> before returning it, so this is not a raw-credential
///     exposure, but it is still GitLab-authored configuration text — wrap regardless.
/// </summary>
public sealed record RemoteMirrorSummary(
    long Id,
    bool? Enabled,
    string? Url,
    string? UpdateStatus,
    DateTimeOffset? LastUpdateAt,
    DateTimeOffset? LastUpdateStartedAt,
    DateTimeOffset? LastSuccessfulUpdateAt,
    string? LastError,
    bool? OnlyProtectedBranches,
    bool? KeepDivergentRefs,
    string? AuthMethod,
    string? MirrorBranchRegex,
    IReadOnlyList<RemoteMirrorHostKeySummary> HostKeys);