namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabZoektNode</c> — one exact-code-search (Zoekt) node's
///     index/search base URLs. Those URLs are GitLab-configured infrastructure addresses, so the tool wraps
///     via <see cref="GitLabContent" />.
/// </summary>
public sealed record ZoektNodeSummary(long? Id, string? IndexBaseUrl, string? SearchBaseUrl);