namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     A protected environment (project scope) or protected deployment tier (group scope): who
///     may deploy to it, and who must approve. Every tool returning this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record ProtectedEnvironmentSummary(
    string? Name,
    IReadOnlyList<DeployAccessLevelSummary> DeployAccessLevels,
    int? RequiredApprovalCount,
    IReadOnlyList<ApprovalRuleSummary> ApprovalRules);