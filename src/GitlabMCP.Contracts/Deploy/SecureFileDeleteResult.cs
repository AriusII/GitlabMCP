namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Result of <c>gitlab_delete_secure_file</c>. Carries no GitLab-authored text at all (just a
///     confirmation flag), so this is the bare, unwrapped payload per CLAUDE.md rule 4.
/// </summary>
public sealed record SecureFileDeleteResult(long SecureFileId, bool Deleted);