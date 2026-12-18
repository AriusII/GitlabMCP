namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabSnippet</c>. Title/Description/AuthorUsername/FileNames
///     are GitLab-authored (personal snippets are GLOBAL — anyone can create one — per
///     mcp-untrusted-content's field inventory), so every tool returning this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record SnippetSummary(
    long Id,
    string? Title,
    string? Description,
    string? Visibility,
    string? AuthorUsername,
    long? ProjectId,
    IReadOnlyList<string> FileNames,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    string? WebUrl);