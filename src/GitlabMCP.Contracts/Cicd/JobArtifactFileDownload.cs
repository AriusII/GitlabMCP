namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     A bounded, base64-encoded download of one file out of a job's artifacts archive
///     (<c>gitlab_get_job_artifact_file</c>, <c>GitLabFileResponse</c> from either
///     <c>IJobArtifactsClient.DownloadFileAsync</c> or <c>DownloadFileForRefAsync</c>). Same shape and same
///     refuse-rather-than-truncate policy as <see cref="JobArtifactArchiveDownload" />, just for one file
///     instead of the whole archive.
/// </summary>
public sealed record JobArtifactFileDownload(
    string? ContentType,
    long? ContentLengthBytes,
    string? FileName,
    string ContentBase64);