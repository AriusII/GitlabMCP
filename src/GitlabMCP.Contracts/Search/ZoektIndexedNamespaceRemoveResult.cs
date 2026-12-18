namespace GitlabMCP.Contracts.Search;

/// <summary>
///     All-scalar confirmation of a namespace removal from a Zoekt index — no GitLab-authored string, so the tool
///     returns this bare (unwrapped).
/// </summary>
public sealed record ZoektIndexedNamespaceRemoveResult(long NodeId, long NamespaceId, bool Removed);