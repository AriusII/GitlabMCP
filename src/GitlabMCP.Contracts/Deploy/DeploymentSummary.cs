namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Deployment projection. Ref/Sha/Status and the associated environment/user names all
///     originate on GitLab, so every tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record DeploymentSummary(
    long Id,
    long? Iid,
    string? Ref,
    string? Sha,
    string? Status,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    string? UserUsername,
    long? EnvironmentId,
    string? EnvironmentName);