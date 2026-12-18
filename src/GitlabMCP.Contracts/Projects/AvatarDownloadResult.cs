namespace GitlabMCP.Contracts.Projects;

public sealed record AvatarDownloadResult(
    string? ContentType,
    long? ContentLengthBytes,
    string? FileName,
    string ContentBase64);