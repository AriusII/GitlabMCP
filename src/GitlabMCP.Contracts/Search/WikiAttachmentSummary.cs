namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabWikiAttachment</c>. <see cref="Markdown" /> is
///     GitLab-generated ready-to-paste markdown embedding the uploaded file, so every tool returning this
///     wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record WikiAttachmentSummary(
    string? FileName,
    string? FilePath,
    string? Branch,
    string? Markdown);