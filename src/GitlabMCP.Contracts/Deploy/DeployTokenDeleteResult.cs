namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Result of <c>gitlab_delete_deploy_token</c>. Carries no GitLab-authored text at all (just a
///     confirmation flag), so this is the bare, unwrapped payload per CLAUDE.md rule 4.
/// </summary>
public sealed record DeployTokenDeleteResult(long DeployTokenId, bool Deleted);