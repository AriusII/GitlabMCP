namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record WorkItemCreateInput(
    string NamespacePath,
    string Title,
    string WorkItemTypeId,
    bool? Confidential,
    WorkItemDescriptionWidgetInput? DescriptionWidget,
    WorkItemLabelsWidgetInput? LabelsWidget,
    WorkItemAssigneesWidgetInput? AssigneesWidget,
    WorkItemStartAndDueDateWidgetInput? StartAndDueDateWidget,
    WorkItemHierarchyWidgetInput? HierarchyWidget);