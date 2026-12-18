namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     One approval rule on a protected environment: a user, group or access level that must
///     sign off on a deployment, and how many of its approvals are required.
///     <see cref="AccessLevelDescription" /> is GitLab-rendered text, so every tool returning a record
///     containing this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record ApprovalRuleSummary(
    long? Id,
    long? UserId,
    long? GroupId,
    int? AccessLevel,
    string? AccessLevelDescription,
    int? RequiredApprovals,
    int? GroupInheritanceType);