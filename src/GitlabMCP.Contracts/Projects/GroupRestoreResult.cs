namespace GitlabMCP.Contracts.Projects;

/// <summary>Bare record: <see cref="Restored" /> is a server-computed bool, no GitLab-authored string involved.</summary>
public sealed record GroupRestoreResult(bool Restored);