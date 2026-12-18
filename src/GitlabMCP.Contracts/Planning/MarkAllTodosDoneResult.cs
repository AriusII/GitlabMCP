namespace GitlabMCP.Contracts.Planning;

/// <summary>Bare record: <c>ITodosClient.MarkAllAsDoneAsync</c> returns no body.</summary>
public sealed record MarkAllTodosDoneResult(bool Done);