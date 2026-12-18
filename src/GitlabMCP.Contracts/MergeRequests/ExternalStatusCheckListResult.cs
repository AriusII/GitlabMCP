namespace GitlabMCP.Contracts.MergeRequests;

public sealed record ExternalStatusCheckListResult(IReadOnlyList<ExternalStatusCheckSummary> Checks, bool Truncated);