namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabNote</c> as returned by <c>ISearchClient</c>'s note
///     search. Body/AuthorUsername are GitLab-authored, so every tool returning this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record SearchNoteSummary(
    long Id,
    string? Body,
    string? AuthorUsername,
    string? NoteableType,
    long? NoteableId,
    DateTimeOffset? CreatedAt);