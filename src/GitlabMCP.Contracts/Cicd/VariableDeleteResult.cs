namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Result of deleting a CI/CD variable. Carries no GitLab-authored text at all (just a confirmation
///     flag), so this is the bare, unwrapped payload per CLAUDE.md rule 4 — same shape as
///     <see cref="PipelineDeleteResult" /> in <c>PipelineRecords.cs</c>. Shared across
///     <c>gitlab_delete_ci_variable</c>, <c>gitlab_delete_pipeline_schedule_variable</c> and
///     <c>gitlab_delete_instance_variable</c> — all three delete "a CI/CD variable", differing only in scope.
/// </summary>
public sealed record VariableDeleteResult(bool Deleted);