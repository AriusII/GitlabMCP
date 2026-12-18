namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     One published file within a package version (<c>GitLabPackageFile</c>). The checksums are
///     verification hashes, not credentials, so they are safe to return. <see cref="FileName" /> is
///     GitLab-authored (round-tripped from whatever the publisher named it), so every tool returning this
///     wraps via <see cref="GitlabMCP.Contracts.GitLabContent" />.
/// </summary>
public sealed record PackageFileSummary(
    long Id,
    long PackageId,
    string? FileName,
    long? Size,
    DateTimeOffset? CreatedAt,
    string? FileSha256,
    string? FileSha1,
    string? FileMd5);