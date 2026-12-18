namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Result of <c>gitlab_delete_pipeline_schedule</c>. Bare, unwrapped payload — see
///     <see cref="PipelineDeleteResult" />.
/// </summary>
public sealed record PipelineScheduleDeleteResult(bool Deleted);