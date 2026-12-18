namespace GitlabMCP.Contracts.Code;

public sealed record BlameResult(IReadOnlyList<BlameRangeSummary> Ranges, bool Truncated);