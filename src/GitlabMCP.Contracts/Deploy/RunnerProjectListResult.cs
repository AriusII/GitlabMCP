namespace GitlabMCP.Contracts.Deploy;

public sealed record RunnerProjectListResult(IReadOnlyList<RunnerProjectSummary> Projects, bool Truncated);