namespace GitlabMCP.GraphQL.Operations.WorkItems;

/// <summary>
///     The work item node shape common to every operation that returns one — an epic IS a work item whose
///     <see cref="WorkItemType" /> is "Epic".
/// </summary>
public sealed record WorkItemNode(
    string Id,
    string Iid,
    string Title,
    WorkItemState State,
    WorkItemTypeNode WorkItemType,
    string? WebUrl,
    IReadOnlyList<WorkItemWidgetEntry>? Widgets);