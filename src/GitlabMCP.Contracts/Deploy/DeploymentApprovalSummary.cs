namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Confirms an approval or rejection was recorded against a deployment. Status/comment/username
///     are GitLab-authored or caller-supplied text round-tripped through GitLab, so the tool returning this
///     wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record DeploymentApprovalSummary(
    string? UserUsername,
    string? Status,
    DateTimeOffset? CreatedAt,
    string? Comment);