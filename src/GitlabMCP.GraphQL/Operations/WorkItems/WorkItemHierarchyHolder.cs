namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record WorkItemHierarchyHolder(string Id, IReadOnlyList<WorkItemWidgetEntry>? Widgets);