namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Bounded, base64-encoded download of a secure file's raw contents (<c>gitlab_download_secure_file</c>)
///     — mirrors <c>CicdTools</c>' job-artifact-file and <c>InfraTools</c>' attestation download shape: the
///     tool refuses via <c>McpException</c> rather than silently truncating binary content past its byte
///     limit. <see cref="FileName" /> is GitLab-stored text, so the tool wraps via <c>GitLabContent</c>. The
///     content itself is a live secret (a certificate, provisioning profile or keystore) even though it is
///     not on CLAUDE.md's closed secret-field list — callers must handle and store it accordingly.
/// </summary>
public sealed record SecureFileDownload(
    string? ContentType,
    long? ContentLengthBytes,
    string? FileName,
    string ContentBase64);