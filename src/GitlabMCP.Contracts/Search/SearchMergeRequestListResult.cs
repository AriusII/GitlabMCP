namespace GitlabMCP.Contracts.Search;

public sealed record SearchMergeRequestListResult(
    IReadOnlyList<SearchMergeRequestSummary> MergeRequests,
    bool Truncated);