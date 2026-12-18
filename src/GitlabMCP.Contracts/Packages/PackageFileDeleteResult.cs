namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     All-scalar confirmation of a file delete — no GitLab-authored string, so the tool returns this bare
///     (unwrapped).
/// </summary>
public sealed record PackageFileDeleteResult(long PackageId, long PackageFileId, bool Deleted);