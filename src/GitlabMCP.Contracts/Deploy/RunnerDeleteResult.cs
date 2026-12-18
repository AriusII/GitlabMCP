namespace GitlabMCP.Contracts.Deploy;

public sealed record RunnerDeleteResult(long RunnerId, bool Deleted);