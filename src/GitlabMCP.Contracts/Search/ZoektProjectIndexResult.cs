namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabZoektProjectIndexResult</c> — the background job id GitLab
///     enqueued for a reindex. GitLab-generated, so the tool wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record ZoektProjectIndexResult(string? JobId);