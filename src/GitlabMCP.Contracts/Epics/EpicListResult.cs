namespace GitlabMCP.Contracts.Epics;

public sealed record EpicListResult(IReadOnlyList<EpicSummary> Epics, bool HasMore, string? NextCursor);