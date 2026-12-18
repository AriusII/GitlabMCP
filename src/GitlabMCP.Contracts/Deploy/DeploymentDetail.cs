namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Full deployment detail, including the triggering CI job and the most recent approval
///     decision. GitLab-authored text throughout, so every tool returning this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record DeploymentDetail(
    long Id,
    long? Iid,
    string? Ref,
    string? Sha,
    string? Status,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    string? UserUsername,
    long? EnvironmentId,
    string? EnvironmentName,
    long? DeployableId,
    string? DeployableName,
    string? DeployableStatus,
    string? DeployableWebUrl,
    int? PendingApprovalCount,
    string? LatestApprovalStatus,
    string? LatestApprovalUserUsername,
    DateTimeOffset? LatestApprovalCreatedAt);