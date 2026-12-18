namespace GitlabMCP.Contracts.Search;

public sealed record SearchIssueListResult(IReadOnlyList<SearchIssueSummary> Issues, bool Truncated);