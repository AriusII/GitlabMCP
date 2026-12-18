namespace GitlabMCP.Contracts.Projects;

public sealed record ProjectMemberListResult(IReadOnlyList<ProjectMemberSummary> Members, bool Truncated);