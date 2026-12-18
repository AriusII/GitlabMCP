namespace GitlabMCP.Contracts.Projects;

public sealed record GroupIssueListResult(IReadOnlyList<GroupIssueSummary> Issues, bool Truncated);