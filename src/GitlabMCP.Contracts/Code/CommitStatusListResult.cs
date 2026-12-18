namespace GitlabMCP.Contracts.Code;

public sealed record CommitStatusListResult(IReadOnlyList<CommitStatusSummary> Statuses, bool Truncated);