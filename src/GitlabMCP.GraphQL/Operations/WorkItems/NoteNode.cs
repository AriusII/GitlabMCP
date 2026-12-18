namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record NoteNode(string Id, string Body, DateTimeOffset CreatedAt);