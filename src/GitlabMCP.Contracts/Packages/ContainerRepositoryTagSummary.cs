namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     One tag on a container repository (<c>GitLabRegistryRepositoryTag</c>) — <see cref="Location" /> embeds
///     the repository path, so every tool returning this wraps via <see cref="GitlabMCP.Contracts.GitLabContent" />.
/// </summary>
public sealed record ContainerRepositoryTagSummary(string? Name, string? Path, string? Location);