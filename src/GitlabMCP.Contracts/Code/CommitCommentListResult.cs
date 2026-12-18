namespace GitlabMCP.Contracts.Code;

public sealed record CommitCommentListResult(IReadOnlyList<CommitCommentSummary> Comments, bool Truncated);