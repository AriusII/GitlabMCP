namespace GitlabMCP.Contracts.MergeRequests;

public sealed record MergeRequestDiffListResult(IReadOnlyList<DiffFileSummary> Files, bool Truncated);