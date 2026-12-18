namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Result of <c>gitlab_remove_job_token_allowlist_entry</c>. Carries no GitLab-authored text at all (just
///     a confirmation flag), so this is the bare, unwrapped payload per CLAUDE.md rule 4.
/// </summary>
public sealed record AllowlistEntryDeleteResult(bool Removed);