namespace GitlabMCP.Contracts.Planning;

public sealed record RelatedMergeRequestListResult(
    IReadOnlyList<RelatedMergeRequestSummary> MergeRequests,
    bool Truncated);