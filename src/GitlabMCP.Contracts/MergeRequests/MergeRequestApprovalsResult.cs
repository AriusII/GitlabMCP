namespace GitlabMCP.Contracts.MergeRequests;

/// <summary>
///     Combines the approvers view (<c>GetApprovalsAsync</c>) and the rule-by-rule view (<c>GetApprovalStateAsync</c>
///     ) in one payload.
/// </summary>
public sealed record MergeRequestApprovalsResult(
    bool? Approved,
    bool? UserHasApproved,
    bool? UserCanApprove,
    IReadOnlyList<string> ApprovedBy,
    IReadOnlyList<MergeRequestApprovalRuleState> Rules);