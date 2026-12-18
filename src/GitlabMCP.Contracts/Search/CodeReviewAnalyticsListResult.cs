namespace GitlabMCP.Contracts.Search;

public sealed record CodeReviewAnalyticsListResult(IReadOnlyList<CodeReviewAnalyticsItemSummary> Items, bool Truncated);