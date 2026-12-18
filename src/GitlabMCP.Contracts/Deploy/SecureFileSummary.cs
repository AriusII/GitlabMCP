namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Secure file metadata only — never the file contents (the client's <c>ListAsync</c> never
///     fetches them either). Name is a caller-chosen filename stored and returned by GitLab, so the tool
///     returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record SecureFileSummary(
    long Id,
    string? Name,
    string? Checksum,
    string? ChecksumAlgorithm,
    string? FileExtension,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ExpiresAt);