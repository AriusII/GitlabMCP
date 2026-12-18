namespace GitlabMCP.Contracts.MergeRequests;

public sealed record MergeRequestListResult(IReadOnlyList<MergeRequestSummary> MergeRequests, bool Truncated);