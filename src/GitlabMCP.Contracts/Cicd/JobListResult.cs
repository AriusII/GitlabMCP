namespace GitlabMCP.Contracts.Cicd;

public sealed record JobListResult(IReadOnlyList<JobSummary> Jobs, bool Truncated);