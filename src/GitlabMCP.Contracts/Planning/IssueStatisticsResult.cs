namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Bare record: <c>GitLab.Client.Models.GitLabIssueCounts</c> is three plain integers with no
///     GitLab-authored string anywhere in the payload (DEC-007's rare all-scalar bucket).
/// </summary>
public sealed record IssueStatisticsResult(int? Opened, int? Closed, int? All);