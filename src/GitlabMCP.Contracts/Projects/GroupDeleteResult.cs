namespace GitlabMCP.Contracts.Projects;

/// <summary>Bare record: <see cref="Deleted" /> is a server-computed bool, no GitLab-authored string involved.</summary>
public sealed record GroupDeleteResult(bool Deleted);