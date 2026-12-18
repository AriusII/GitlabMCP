namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabKnowledgeGraphNamespace</c> — an id, a root-namespace id
///     and a timestamp only. No GitLab-authored string reaches this record, so the list tool declares the
///     bare record rather than <see cref="GitLabContent" /> (DEC-007's all-scalar exception).
/// </summary>
public sealed record KnowledgeGraphNamespaceSummary(
    long? Id,
    long? RootNamespaceId,
    DateTimeOffset? CreatedAt);