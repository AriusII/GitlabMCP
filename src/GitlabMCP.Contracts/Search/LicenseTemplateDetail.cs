namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Full projection of <c>GitLab.Client.Models.GitLabLicenseTemplate</c>, including <see cref="Content" />
///     (with the <c>[project]</c>/<c>[fullname]</c> placeholders filled in when the caller supplied them) —
///     unlike <see cref="LicenseTemplateSummary" /> above, which a list caller uses and which deliberately
///     omits the full text specifically to avoid its token cost. Every string here is GitLab-served text, so
///     the tool wraps via <see cref="GitLabContent" />. A full license text (e.g. GPL-3.0/AGPL-3.0) can run to
///     ~35,000 characters, so <see cref="Content" /> is capped like every other unbounded-text tool in this
///     domain; <see cref="ContentTruncated" /> says whether it was cut.
/// </summary>
public sealed record LicenseTemplateDetail(
    string Key,
    string? Name,
    string? Nickname,
    string? HtmlUrl,
    string? SourceUrl,
    bool? Popular,
    string? Description,
    IReadOnlyList<string> Conditions,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<string> Limitations,
    string? Content,
    bool ContentTruncated);