namespace GitlabMCP.Contracts.Deploy;

public sealed record RunnerControllerListResult(IReadOnlyList<RunnerControllerSummary> Controllers, bool Truncated);