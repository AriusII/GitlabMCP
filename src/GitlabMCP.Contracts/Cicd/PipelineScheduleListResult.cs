namespace GitlabMCP.Contracts.Cicd;

public sealed record PipelineScheduleListResult(IReadOnlyList<PipelineScheduleSummary> Schedules, bool Truncated);