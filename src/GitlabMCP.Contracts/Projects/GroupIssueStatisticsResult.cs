namespace GitlabMCP.Contracts.Projects;

/// <summary>
///     Bare record: every field is a server-computed count (<c>GitLabGroupIssueCounts</c> carries only
///     three <c>int?</c> properties) — no GitLab-authored string anywhere in it.
/// </summary>
public sealed record GroupIssueStatisticsResult(int? All, int? Opened, int? Closed);