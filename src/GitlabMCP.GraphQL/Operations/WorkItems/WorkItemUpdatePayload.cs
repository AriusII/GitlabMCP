namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record WorkItemUpdatePayload(WorkItemNode? WorkItem, IReadOnlyList<string> Errors);