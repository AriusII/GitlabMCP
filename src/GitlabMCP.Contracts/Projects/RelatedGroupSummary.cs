namespace GitlabMCP.Contracts.Projects;

/// <summary>
///     Shared shape for a related-group entry regardless of which of the three GitLab.Client models produced
///     it (<c>GitLabPublicGroupDetails</c> for ancestors, <c>GitLabGroup</c> for invited/share-location
///     results) — the fields below are the intersection both types actually carry.
/// </summary>
public sealed record RelatedGroupSummary(long Id, string? Name, string? FullName, string? FullPath, string? WebUrl);