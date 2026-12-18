namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabTemplateSummary</c> — one Dockerfile/<c>.gitignore</c>/CI-YAML
///     template's key and display name (metadata only, no body). Both fields are GitLab-shipped catalog text,
///     so every tool returning this wraps via <see cref="GitLabContent" /> — the flat string test applies even
///     to catalog data, same as <see cref="LicenseTemplateSummary" /> above.
/// </summary>
public sealed record TemplateCatalogEntry(string Key, string Name);