namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabTimeStats</c>. The human-readable fields are
///     GitLab-formatted text, so a tool returning this wraps via <c>GitLabContent</c>.
/// </summary>
public sealed record TimeStatsSummary(
    long TimeEstimateSeconds,
    long TotalTimeSpentSeconds,
    string? HumanTimeEstimate,
    string? HumanTotalTimeSpent);