namespace GitlabMCP.Contracts.Deploy;

public sealed record RunnerJobListResult(IReadOnlyList<RunnerJobSummary> Jobs, bool Truncated);