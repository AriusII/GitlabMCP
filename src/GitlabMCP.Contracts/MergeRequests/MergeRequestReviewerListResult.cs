namespace GitlabMCP.Contracts.MergeRequests;

public sealed record MergeRequestReviewerListResult(IReadOnlyList<ReviewerSummary> Reviewers, bool Truncated);