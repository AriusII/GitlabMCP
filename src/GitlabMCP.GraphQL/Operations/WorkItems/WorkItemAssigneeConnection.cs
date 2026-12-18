namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record WorkItemAssigneeConnection(IReadOnlyList<WorkItemUser>? Nodes);
