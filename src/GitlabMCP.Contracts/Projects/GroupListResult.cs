namespace GitlabMCP.Contracts.Projects;

public sealed record GroupListResult(IReadOnlyList<GroupSummary> Groups, bool Truncated);