namespace GitlabMCP.Contracts.Code;

/// <summary>
///     Result of creating a file (<c>gitlab_create_file</c>). Content is deliberately omitted — the caller
///     just sent it and does not need it echoed back.
/// </summary>
public sealed record RepositoryFileSummary(
    string? FileName,
    string? FilePath,
    string? Ref,
    long? Size,
    string? BlobId,
    string? CommitId,
    bool? ExecuteFilemode);