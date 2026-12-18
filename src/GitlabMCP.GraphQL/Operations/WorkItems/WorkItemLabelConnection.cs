namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record WorkItemLabelConnection(IReadOnlyList<WorkItemLabel>? Nodes);
