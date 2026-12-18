namespace GitlabMCP.Contracts.Planning;

public sealed record BoardSummary(
    long Id,
    string? Name,
    int? Weight,
    bool? HideBacklogList,
    bool? HideClosedList,
    int ListCount);