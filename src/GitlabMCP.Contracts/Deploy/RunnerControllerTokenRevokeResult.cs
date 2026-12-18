namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Every field is a non-string scalar, so the tool returning this declares the bare record
///     rather than <see cref="GitLabContent.Wrap{T}" />.
/// </summary>
public sealed record RunnerControllerTokenRevokeResult(long RunnerControllerId, long TokenId, bool Revoked);