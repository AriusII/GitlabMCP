namespace GitlabMCP.Contracts.MergeRequests;

public sealed record MergeRequestIssueListResult(IReadOnlyList<IssueRefSummary> Issues, bool Truncated);