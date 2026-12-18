namespace GitlabMCP.Contracts.Lifecycle;

/// <summary>
///     Headers-only summary of a group export archive. Deliberately excludes the archive body: the tool
///     disposes the underlying <c>GitLabFileResponse</c> without reading its <c>Content</c> stream.
/// </summary>
public sealed record GroupExportDownloadInfo(
    string? FileName,
    string? ContentType,
    long? ContentLengthBytes,
    int StatusCode);