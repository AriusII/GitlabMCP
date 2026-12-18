namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabCodeReviewAnalyticsItem</c>. The library types
///     <c>Author</c>/<c>Milestone</c>/<c>ApprovedBy</c> as raw <c>JsonElement</c> (the spec declares no
///     schema for them there), so the mapper picks the one or two fields a caller needs out of each rather
///     than passing the element through. Title/AuthorUsername/MilestoneTitle/ApprovedByUsernames are all
///     GitLab-authored, so the tool wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record CodeReviewAnalyticsItemSummary(
    long Iid,
    string? Title,
    string? State,
    string? AuthorUsername,
    string? MilestoneTitle,
    IReadOnlyList<string> ApprovedByUsernames,
    int? NotesCount,
    int? ReviewTimeSeconds,
    string? DiffStats,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    string? WebUrl);