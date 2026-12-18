namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record WorkItemUpdateInput(
    string Id,
    string? Title,
    string? StateEvent,
    WorkItemDescriptionWidgetInput? DescriptionWidget,
    WorkItemLabelsUpdateWidgetInput? LabelsWidget,
    WorkItemAssigneesWidgetInput? AssigneesWidget,
    WorkItemStartAndDueDateWidgetInput? StartAndDueDateWidget,
    WorkItemHierarchyWidgetInput? HierarchyWidget);