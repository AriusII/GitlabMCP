namespace GitlabMCP.Contracts.People;

/// <summary>
///     GitLab's delete-SSH-key endpoints return no body; both fields are the caller's own input, so this is
///     the rare bare-record case.
/// </summary>
public sealed record SshKeyDeletionResult(long KeyId, long? UserId);