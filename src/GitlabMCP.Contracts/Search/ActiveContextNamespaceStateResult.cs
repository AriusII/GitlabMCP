namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabActiveContextCodeEnabledNamespace</c>. <see cref="State" />
///     is GitLab-reported text ("pending"/"ready"), so the tool wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record ActiveContextNamespaceStateResult(
    long? Id,
    long? NamespaceId,
    long? ConnectionId,
    string? State,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt);