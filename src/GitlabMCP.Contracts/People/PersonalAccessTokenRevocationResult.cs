namespace GitlabMCP.Contracts.People;

/// <summary>
///     GitLab's revoke endpoints return no body; <see cref="TokenId" /> is the caller's own input (null means
///     "the token that authenticated this call"), so this is the rare bare-record case.
/// </summary>
public sealed record PersonalAccessTokenRevocationResult(long? TokenId);