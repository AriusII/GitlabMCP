namespace GitlabMCP.Contracts.Projects;

/// <summary>
///     Bare record: <c>GitLabProjectSecuritySettings</c> carries only an id, two timestamps and boolean
///     toggles — no GitLab-authored string, so this stays outside <c>GitLabContent.Wrap</c>.
/// </summary>
public sealed record ProjectSecuritySettingsResult(
    long? ProjectId,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    bool? SecretPushProtectionEnabled,
    bool? PreReceiveSecretDetectionEnabled,
    bool? FastDependencyPathsEnabled,
    bool? ValidityChecksEnabled);