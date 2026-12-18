namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Confirms a disable call. GitLab answers this endpoint with an empty 204 body, so every field here is
///     either the caller's own input (<see cref="NamespaceId" />, echoed back) or a server-computed flag —
///     nothing GitLab-authored — so this is the bare-record case, not <see cref="GitLabContent" />.
/// </summary>
public sealed record KnowledgeGraphDisableResult(string NamespaceId, bool Disabled);