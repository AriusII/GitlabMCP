namespace GitlabMCP.Contracts.MergeRequests;

public sealed record MergeTrainListResult(IReadOnlyList<MergeTrainCarSummary> Cars, bool Truncated);