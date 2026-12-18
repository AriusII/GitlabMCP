namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabSearchMigration</c>. <c>MigrationState</c> is an untyped
///     <c>JsonElement</c> in the library (no declared schema for it) and is deliberately omitted rather than
///     passed through untyped — <c>gitlab_list_search_migrations</c> already exposes the raw JSON for callers
///     that need it. <see cref="Name" /> is GitLab-generated text, so the tool wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record SearchMigrationSummary(
    long Version,
    string? Name,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    bool? Completed,
    bool? Obsolete);