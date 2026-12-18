namespace GitlabMCP.Contracts.Cicd;

/// <summary>A cron-triggered pipeline schedule (<c>gitlab_create_pipeline_schedule</c>).</summary>
public sealed record PipelineScheduleSummary(
    long Id,
    string? Description,
    string? Ref,
    string? Cron,
    string? CronTimezone,
    DateTimeOffset? NextRunAt,
    bool? Active,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    string? OwnerUsername,
    long? LastPipelineId,
    string? LastPipelineStatus);