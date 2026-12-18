namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Result of <c>gitlab_delete_job_artifacts</c>. Carries no GitLab-authored text at all (just a
///     confirmation flag), so this is the bare, unwrapped payload per CLAUDE.md rule 4 — same shape as
///     <see cref="DeleteAllArtifactsResult" />, just for one job instead of the whole project.
/// </summary>
public sealed record JobArtifactsDeleteResult(bool Deleted);