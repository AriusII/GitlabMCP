namespace GitlabMCP.GraphQL.Operations.WorkItems;

/// <summary>
///     One element of GitLab's polymorphic <c>widgets</c> array. GraphQL merges every requested inline
///     fragment's fields into the same flat JSON object per element; only the fields matching that element's
///     actual widget <see cref="Type" /> are populated, the rest are absent (null here). Flattening onto one
///     record — rather than one CLR type per widget kind — keeps the type count bounded regardless of how
///     many widget kinds a future query adds.
/// </summary>
public sealed record WorkItemWidgetEntry(
    string Type,
    string? Description,
    IReadOnlyList<WorkItemLabel>? Labels,
    IReadOnlyList<WorkItemUser>? Assignees,
    string? StartDate,
    string? DueDate,
    string? HealthStatus,
    bool? HasParent,
    bool? HasChildren,
    WorkItemNode? Parent,
    WorkItemChildConnection? Children);