namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabActiveContextCollectionDetail</c>. <c>Name</c> is a
///     GitLab-assigned collection identifier (e.g. <c>gitlab_active_context_code</c>) and <c>Options</c>
///     arrives as raw <c>JsonElement</c> (surfaced here as its JSON text, not re-typed), so this is
///     GitLab-served text and the tool wraps via <see cref="GitLabContent" />. <see cref="OptionsJson" /> is an
///     unbounded raw-JSON passthrough, so it is capped like the raw-JSON text
///     <c>gitlab_list_search_migrations</c> returns; <see cref="OptionsJsonTruncated" /> says whether it was cut.
/// </summary>
public sealed record ActiveContextCollectionResult(
    long? Id,
    string? Name,
    long? ConnectionId,
    string? OptionsJson,
    bool OptionsJsonTruncated,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt);