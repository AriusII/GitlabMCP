namespace GitlabMCP.Contracts.Deploy;

public sealed record RunnerManagerListResult(IReadOnlyList<RunnerManagerSummary> Managers, bool Truncated);