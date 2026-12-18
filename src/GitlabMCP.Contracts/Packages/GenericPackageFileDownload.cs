namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     A bounded, base64-encoded download of one generic package file (<c>GitLabFileResponse</c>) —
///     mirrors <c>InfraTools</c>' attestation-download shape: the tool refuses via <c>McpException</c>
///     rather than silently truncating a binary artifact past its byte limit.
/// </summary>
public sealed record GenericPackageFileDownload(
    string? ContentType,
    long? ContentLengthBytes,
    string? FileName,
    string ContentBase64);