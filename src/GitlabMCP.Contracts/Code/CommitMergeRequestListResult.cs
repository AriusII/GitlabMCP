namespace GitlabMCP.Contracts.Code;

public sealed record CommitMergeRequestListResult(
    IReadOnlyList<CommitMergeRequestSummary> MergeRequests,
    bool Truncated);