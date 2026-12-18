namespace GitlabMCP.Contracts.Deploy;

public sealed record RunnerListResult(IReadOnlyList<RunnerSummary> Runners, bool Truncated);