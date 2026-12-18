namespace GitlabMCP.Contracts.Projects;

public sealed record ProjectAliasListResult(IReadOnlyList<ProjectAliasSummary> Aliases, bool Truncated);