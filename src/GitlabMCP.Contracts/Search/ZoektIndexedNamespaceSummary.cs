namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabZoektIndexedNamespace</c> — every field is a numeric id
///     (shard/node/namespace ids, a replica-count override). No GitLab-authored *string* reaches this
///     record, so the tools returning it declare the bare record rather than
///     <see cref="GitLabContent" /> (DEC-007's all-scalar exception).
/// </summary>
public sealed record ZoektIndexedNamespaceSummary(
    long? Id,
    long? ZoektShardId,
    long? ZoektNodeId,
    long? NamespaceId,
    int? NumberOfReplicasOverride);