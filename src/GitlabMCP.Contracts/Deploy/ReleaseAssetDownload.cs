namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Bounded, base64-encoded download of one asset file attached to a release
///     (<c>gitlab_download_release_asset</c>) — mirrors <c>CicdTools</c>' job-artifact-file and
///     <c>InfraTools</c>' attestation download shape: the tool refuses via <c>McpException</c> rather than
///     silently truncating binary content past its byte limit. <see cref="FileName" /> is GitLab-reported, so
///     the tool wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record ReleaseAssetDownload(
    string? ContentType,
    long? ContentLengthBytes,
    string? FileName,
    string ContentBase64);