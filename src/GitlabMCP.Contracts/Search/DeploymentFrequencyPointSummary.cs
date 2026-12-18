namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabDeploymentFrequency</c>. GitLab's OpenAPI document types
///     all three members as plain strings rather than numbers/dates (the library's own remark on the type),
///     so every field here is a GitLab-computed *string*, not a server-typed scalar — the tool wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record DeploymentFrequencyPointSummary(string? Value, string? From, string? To);