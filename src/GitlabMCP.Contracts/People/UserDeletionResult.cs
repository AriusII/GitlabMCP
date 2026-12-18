namespace GitlabMCP.Contracts.People;

/// <summary>
///     GitLab's delete-user endpoint returns no body; both fields are the caller's own input, so this is the
///     rare bare-record case.
/// </summary>
public sealed record UserDeletionResult(long UserId, bool HardDelete);