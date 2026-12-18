namespace GitlabMCP.Contracts.Lifecycle;

public sealed record AdminModelRecordListResult(IReadOnlyList<AdminModelRecordSummary> Records, bool Truncated);