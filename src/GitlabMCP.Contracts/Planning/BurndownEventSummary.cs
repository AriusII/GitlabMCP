namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     One burndown event of a milestone (Premium/Ultimate only). <c>Action</c> is GitLab's own
///     fixed vocabulary ("created"/"closed"/"reopened" etc.), not free text, but it still travels through
///     <c>GitLabContent</c> along with the rest of the result.
/// </summary>
public sealed record BurndownEventSummary(string? Action, DateTimeOffset? CreatedAt, int? Weight);