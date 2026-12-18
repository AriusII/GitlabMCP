namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabIssueLink</c> as returned by
///     <c>IIssuesClient.CreateLinkAsync</c>, distinct from <see cref="IssueLinkSummary" />, which projects
///     the issue-shaped entries <c>ListLinksAsync</c> returns.
/// </summary>
public sealed record IssueLinkResult(
    long LinkId,
    string? LinkType,
    IssueSummary? SourceIssue,
    IssueSummary? TargetIssue);