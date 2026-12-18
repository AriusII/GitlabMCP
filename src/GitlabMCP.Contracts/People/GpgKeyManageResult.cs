namespace GitlabMCP.Contracts.People;

/// <summary>
///     GitLab's delete/revoke GPG key endpoints return no body; every field here is the caller's own input,
///     so this is the rare bare-record case.
/// </summary>
public sealed record GpgKeyManageResult(long KeyId, string Action, long? UserId);