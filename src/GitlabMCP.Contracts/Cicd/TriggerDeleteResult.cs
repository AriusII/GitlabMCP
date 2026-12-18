namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Result of <c>gitlab_delete_trigger</c>. Carries no GitLab-authored text at all (just a confirmation
///     flag), so this is the bare, unwrapped payload per CLAUDE.md rule 4 — same shape as
///     <see cref="PipelineDeleteResult" /> in <c>PipelineRecords.cs</c>.
/// </summary>
public sealed record TriggerDeleteResult(bool Deleted);