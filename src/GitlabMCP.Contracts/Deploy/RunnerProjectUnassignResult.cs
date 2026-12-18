namespace GitlabMCP.Contracts.Deploy;

public sealed record RunnerProjectUnassignResult(long RunnerId, bool Unassigned);