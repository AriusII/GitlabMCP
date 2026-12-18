namespace GitlabMCP.Contracts.MergeRequests;

public sealed record MergeRequestApprovalRuleState(
    long? Id,
    string? Name,
    int? ApprovalsRequired,
    bool? Approved,
    IReadOnlyList<string> ApprovedBy);