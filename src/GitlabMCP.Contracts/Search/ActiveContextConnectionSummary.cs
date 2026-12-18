namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabActiveContextConnection</c>. <see cref="Name" />/
///     <see cref="AdapterClass" />/<see cref="Prefix" /> are GitLab-configured connection metadata
///     (instance-administrator authored), so every tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record ActiveContextConnectionSummary(
    long? Id,
    string? Name,
    string? AdapterClass,
    string? Prefix,
    bool? Active,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt);