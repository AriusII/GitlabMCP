namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     A bounded, base64-encoded download of a job's whole artifacts archive (<c>gitlab_download_job_artifacts</c>,
///     <c>GitLabFileResponse</c> from either <c>IJobArtifactsClient.DownloadAsync</c> or
///     <c>DownloadForRefAsync</c>) — mirrors <c>InfraTools</c>' attestation-download shape: the tool refuses
///     via <c>McpException</c> rather than silently truncating a binary archive past its byte limit.
///     <see cref="FileName" /> is GitLab-controlled (normally <c>artifacts.zip</c>), so the tool wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record JobArtifactArchiveDownload(
    string? ContentType,
    long? ContentLengthBytes,
    string? FileName,
    string ContentBase64);