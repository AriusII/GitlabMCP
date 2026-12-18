namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     One deploy-access entry on a protected environment: a user, a group, a deploy key, a
///     member role, or a bare access level allowed to deploy. <see cref="AccessLevelDescription" /> and
///     <see cref="MemberRoleName" /> are GitLab-rendered text, so every tool returning a record containing
///     this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record DeployAccessLevelSummary(
    long? Id,
    int? AccessLevel,
    string? AccessLevelDescription,
    long? DeployKeyId,
    long? UserId,
    long? GroupId,
    long? MemberRoleId,
    string? MemberRoleName,
    int? GroupInheritanceType);