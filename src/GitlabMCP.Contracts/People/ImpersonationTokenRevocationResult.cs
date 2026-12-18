namespace GitlabMCP.Contracts.People;

/// <summary>
///     GitLab's revoke-impersonation-token endpoint returns no body; both fields are the caller's own input,
///     so this is the rare bare-record case.
/// </summary>
public sealed record ImpersonationTokenRevocationResult(long UserId, long TokenId);