namespace GitlabMCP.Contracts.Code;

public sealed record DiffListResult(IReadOnlyList<DiffSummary> Diffs, bool Truncated);