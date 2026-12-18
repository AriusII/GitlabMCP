namespace GitlabMCP.Contracts.People;

/// <summary>
///     GitLab's revoke endpoints return no body; every field here is the caller's own input, so this is the
///     rare bare-record case.
/// </summary>
public sealed record ResourceAccessTokenRevocationResult(long TokenId, string Scope);