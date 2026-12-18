namespace GitlabMCP.Contracts.MergeRequests;

public sealed record IssueRefSummary(long Iid, string? Title, string? State, string? WebUrl);