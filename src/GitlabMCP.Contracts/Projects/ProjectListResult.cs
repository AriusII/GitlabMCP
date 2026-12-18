namespace GitlabMCP.Contracts.Projects;

public sealed record ProjectListResult(IReadOnlyList<ProjectSummary> Projects, bool Truncated);