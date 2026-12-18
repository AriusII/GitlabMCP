namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Confirms a registration/authentication token reset happened and reports the new token's expiry only.
///     Deliberately omits <c>GitLabRunnerToken.Token</c> — named explicitly on CLAUDE.md's closed
///     secret-field list, so the new token's value itself is never returned by this server. Every field is a
///     non-string scalar, so the tools returning this declare the bare record rather than
///     <see cref="GitLabContent.Wrap{T}" />.
/// </summary>
public sealed record RunnerTokenResetResult(DateTimeOffset? TokenExpiresAt);