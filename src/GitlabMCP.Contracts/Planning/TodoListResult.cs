namespace GitlabMCP.Contracts.Planning;

public sealed record TodoListResult(IReadOnlyList<TodoSummary> Todos, bool Truncated);