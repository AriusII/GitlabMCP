namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Result of <c>gitlab_set_job_token_scope</c>. Carries no GitLab-authored text at all (just the flag the
///     caller asked to set), so this is the bare, unwrapped payload per CLAUDE.md rule 4.
/// </summary>
public sealed record JobTokenScopeUpdateResult(bool Enabled);