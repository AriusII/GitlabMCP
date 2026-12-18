namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record WorkItemLabelsWidgetInput(IReadOnlyList<string>? LabelIds);