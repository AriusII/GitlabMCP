namespace GitlabMCP.Contracts.Projects;

public sealed record ProjectUploadDownloadResult(
    string? ContentType,
    long? ContentLengthBytes,
    string? FileName,
    string ContentBase64);