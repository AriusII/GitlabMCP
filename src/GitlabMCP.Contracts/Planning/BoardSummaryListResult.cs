namespace GitlabMCP.Contracts.Planning;

public sealed record BoardSummaryListResult(IReadOnlyList<BoardSummary> Boards, bool Truncated);