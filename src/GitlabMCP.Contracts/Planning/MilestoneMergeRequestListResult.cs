namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Reuses <see cref="RelatedMergeRequestSummary" /> (declared alongside the issue-adjacent
///     merge-request projection in IssueRecords.cs) for the merge requests assigned to a milestone.
/// </summary>
public sealed record MilestoneMergeRequestListResult(
    IReadOnlyList<RelatedMergeRequestSummary> MergeRequests,
    bool Truncated);