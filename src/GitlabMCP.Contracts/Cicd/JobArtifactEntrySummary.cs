namespace GitlabMCP.Contracts.Cicd;

/// <summary>One entry (file or directory) inside a job's artifacts archive (<c>gitlab_list_job_artifacts</c>).</summary>
public sealed record JobArtifactEntrySummary(
    string? Name,
    string? Path,
    string? Type,
    long? Size,
    string? Mode);