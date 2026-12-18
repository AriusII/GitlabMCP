namespace GitlabMCP.Contracts.MergeRequests;

public sealed record MergeRequestCommitListResult(IReadOnlyList<CommitSummary> Commits, bool Truncated);