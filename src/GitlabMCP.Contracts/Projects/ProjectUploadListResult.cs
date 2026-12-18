namespace GitlabMCP.Contracts.Projects;

public sealed record ProjectUploadListResult(IReadOnlyList<ProjectUploadSummary> Uploads, bool Truncated);