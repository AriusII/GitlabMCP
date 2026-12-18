namespace GitlabMCP.Contracts.Projects;

/// <summary>
///     Bare record: <see cref="Updated" /> is a server-computed bool and <see cref="SecretPushProtectionEnabled" />
///     echoes the caller's own request value back — no GitLab-authored string involved.
/// </summary>
public sealed record GroupSecuritySettingsUpdateResult(bool Updated, bool SecretPushProtectionEnabled);