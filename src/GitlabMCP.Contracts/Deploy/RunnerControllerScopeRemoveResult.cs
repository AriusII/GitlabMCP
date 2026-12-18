namespace GitlabMCP.Contracts.Deploy;

public sealed record RunnerControllerScopeRemoveResult(long RunnerControllerId, long? RunnerId, bool Removed);