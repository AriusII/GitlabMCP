namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     All-scalar confirmation of a tag delete — no GitLab-authored string, so the tool returns this bare
///     (unwrapped).
/// </summary>
public sealed record ContainerRepositoryTagDeleteResult(long RepositoryId, bool Deleted);