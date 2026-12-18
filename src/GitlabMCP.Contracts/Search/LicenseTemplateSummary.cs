namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabLicenseTemplate</c> — metadata only (key/name/nickname/
///     popular flag/links), never <c>Content</c> (the full license text), which would blow up the token cost
///     of a list call; a caller who wants the full text has GitLab's own template page from
///     <see cref="HtmlUrl" />. Every string here is GitLab-served text, so the tool wraps via
///     <see cref="GitLabContent" /> — the flat string test applies even to catalog data like "MIT License".
/// </summary>
public sealed record LicenseTemplateSummary(
    string Key,
    string? Name,
    string? Nickname,
    bool? Popular,
    string? HtmlUrl,
    string? SourceUrl);