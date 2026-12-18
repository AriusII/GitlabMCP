namespace GitlabMCP.Contracts.Epics;

public sealed record EpicDetail(
    string Id,
    string Iid,
    string Title,
    string State,
    string? WebUrl,
    string? Description,
    IReadOnlyList<string> Labels,
    IReadOnlyList<string> Assignees,
    string? StartDate,
    string? DueDate,
    string? HealthStatus,
    bool HasParent,
    bool HasChildren,
    string? ParentTitle);