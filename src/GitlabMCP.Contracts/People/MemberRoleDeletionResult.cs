namespace GitlabMCP.Contracts.People;

/// <summary>
///     Deleting a member role returns no body; <see cref="Scope" /> is one of the tool's own literals
///     ("instance", "group", "admin"), not GitLab-authored text, so this is the rare bare-record case.
/// </summary>
public sealed record MemberRoleDeletionResult(long MemberRoleId, string Scope);