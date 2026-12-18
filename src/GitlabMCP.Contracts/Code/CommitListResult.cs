namespace GitlabMCP.Contracts.Code;

public sealed record CommitListResult(IReadOnlyList<CommitSummary> Commits, bool Truncated);