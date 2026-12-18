namespace GitlabMCP.Contracts.Projects;

/// <summary>
///     Shared shape for the result of scheduling a storage move on a project, a group (wiki), or a
///     snippet, regardless of which of the three distinct GitLab.Client model types
///     (<c>GitLabProjectRepositoryStorageMove</c>, <c>GitLabGroupRepositoryStorageMove</c>,
///     <c>GitLabSnippetRepositoryStorageMove</c>) produced it. <see cref="EntityId" />/
///     <see cref="EntityDescription" /> are the moved entity's own id and name/path/title.
/// </summary>
public sealed record StorageMoveCreateResult(
    long Id,
    string? State,
    DateTimeOffset? CreatedAt,
    string? SourceStorageName,
    string? DestinationStorageName,
    string? ErrorMessage,
    long? EntityId,
    string? EntityDescription);