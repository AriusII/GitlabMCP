namespace GitlabMCP.Contracts.MergeRequests;

public sealed record ApprovalRuleSummary(
    long Id,
    string? Name,
    string? RuleType,
    int? ApprovalsRequired,
    IReadOnlyList<string> EligibleApprovers,
    IReadOnlyList<string> Users,
    IReadOnlyList<string> Groups,
    bool? AppliesToAllProtectedBranches,
    IReadOnlyList<string> ProtectedBranches);