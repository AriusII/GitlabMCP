namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     A project a project-scoped runner is assigned to. Name/path are GitLab-stored text, so every
///     tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record RunnerProjectSummary(long Id, string? Name, string? PathWithNamespace, string? WebUrl);