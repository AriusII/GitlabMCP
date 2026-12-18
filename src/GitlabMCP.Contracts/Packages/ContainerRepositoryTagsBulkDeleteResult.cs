namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     All-scalar acknowledgement of a scheduled bulk tag delete — GitLab performs the removal
///     asynchronously, so this confirms only that it was queued. No GitLab-authored string, so the tool
///     returns this bare (unwrapped).
/// </summary>
public sealed record ContainerRepositoryTagsBulkDeleteResult(long RepositoryId, bool Scheduled);