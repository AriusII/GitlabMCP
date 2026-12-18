namespace GitlabMCP.Contracts.Search;

public sealed record SearchCommitListResult(IReadOnlyList<SearchCommitSummary> Commits, bool Truncated);