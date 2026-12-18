namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Result of <c>gitlab_run_pipeline_schedule</c>. GitLab acknowledges the trigger with a bare message
///     rather than the pipeline it created, so there is nothing GitLab-authored to return — bare, unwrapped
///     payload per CLAUDE.md rule 4, same shape as <see cref="PipelineDeleteResult" />. Call
///     <c>gitlab_list_pipeline_schedule_pipelines</c> to find the resulting run.
/// </summary>
public sealed record PipelineScheduleRunResult(bool Triggered);