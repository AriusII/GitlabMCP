namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabTemplate</c> — one Dockerfile/<c>.gitignore</c>/CI-YAML
///     template's full body. <see cref="Content" /> is GitLab-shipped template text (for CI YAML, executable
///     pipeline configuration), so the tool wraps via <see cref="GitLabContent" />. Some instance templates
///     (e.g. <c>Auto-DevOps.gitlab-ci.yml</c>) run to tens of KB, so <see cref="Content" /> is capped like
///     every other unbounded-text tool in this domain; <see cref="ContentTruncated" /> says whether it was cut.
/// </summary>
public sealed record TemplateDetail(string Name, string Content, bool ContentTruncated);