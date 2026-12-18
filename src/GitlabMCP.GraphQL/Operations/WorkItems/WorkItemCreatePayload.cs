namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record WorkItemCreatePayload(WorkItemNode? WorkItem, IReadOnlyList<string> Errors);