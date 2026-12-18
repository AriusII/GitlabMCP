namespace GitlabMCP.Contracts.Code;

/// <summary>
///     Result of <c>gitlab_get_file_content</c>. <see cref="Content" /> is decoded from Base64 when GitLab
///     returned it that way; left as GitLab returned it if decoding fails (e.g. genuinely binary content).
///     <see cref="Content" /> is then capped at a fixed character limit — see <see cref="ContentTruncated" /> —
///     since a file read has no caller-supplied size limit the way the list tools in this domain do.
/// </summary>
public sealed record FileContentResult(
    string? FileName,
    string? FilePath,
    string? Ref,
    long? Size,
    string? BlobId,
    string? CommitId,
    string? LastCommitId,
    bool? ExecuteFilemode,
    string? Content,
    bool ContentTruncated);