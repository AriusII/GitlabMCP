namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record WorkItemDeletePayload(WorkItemDeleteNamespace? Namespace, IReadOnlyList<string> Errors);