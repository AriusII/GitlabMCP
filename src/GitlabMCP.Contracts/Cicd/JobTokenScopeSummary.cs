namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Result of <c>gitlab_get_job_token_scope</c> (<c>GitLabProjectJobTokenScope</c>). Both flags are
///     server-computed booleans, with no GitLab-authored string anywhere in the shape, so this is the bare,
///     unwrapped payload per CLAUDE.md rule 4/DEC-007 rather than going through <see cref="GitLabContent" />.
/// </summary>
public sealed record JobTokenScopeSummary(bool? InboundEnabled, bool? OutboundEnabled);