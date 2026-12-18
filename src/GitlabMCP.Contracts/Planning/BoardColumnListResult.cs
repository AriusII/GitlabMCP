namespace GitlabMCP.Contracts.Planning;

public sealed record BoardColumnListResult(IReadOnlyList<BoardColumnSummary> Columns, bool Truncated);