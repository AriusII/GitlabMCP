namespace GitlabMCP.Contracts.Planning;

public sealed record BurndownEventListResult(IReadOnlyList<BurndownEventSummary> Events, bool Truncated);