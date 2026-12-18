namespace GitlabMCP.Contracts.Code;

public sealed record ProtectedBranchSummary(
    long? Id,
    string? Name,
    bool? AllowForcePush,
    IReadOnlyList<AccessLevelSummary> PushAccessLevels,
    IReadOnlyList<AccessLevelSummary> MergeAccessLevels,
    IReadOnlyList<AccessLevelSummary> UnprotectAccessLevels,
    bool? CodeOwnerApprovalRequired,
    bool? Inherited);