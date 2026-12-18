namespace GitlabMCP.Contracts.Projects;

public sealed record ProjectUploadSummary(
    long Id,
    string? Filename,
    long? Size,
    DateTimeOffset? CreatedAt,
    string? UploadedByUsername);