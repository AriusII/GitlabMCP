namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record GetEpicChildrenVariables(string Id, int First, string? After);