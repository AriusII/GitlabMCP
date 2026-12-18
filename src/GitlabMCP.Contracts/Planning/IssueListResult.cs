namespace GitlabMCP.Contracts.Planning;

public sealed record IssueListResult(IReadOnlyList<IssueSummary> Issues, bool Truncated);