namespace GitlabMCP.Contracts.Packages;

/// <summary>Full detail for one image tag (<c>GitLabRegistryRepositoryTagDetails</c>) — digest, size, and revision.</summary>
public sealed record ContainerRepositoryTagDetail(
    string? Name,
    string? Path,
    string? Location,
    string? Revision,
    string? ShortRevision,
    string? Digest,
    DateTimeOffset? CreatedAt,
    long? TotalSize);