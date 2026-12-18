namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record WorkItemLabelsUpdateWidgetInput(
    IReadOnlyList<string>? AddLabelIds,
    IReadOnlyList<string>? RemoveLabelIds);