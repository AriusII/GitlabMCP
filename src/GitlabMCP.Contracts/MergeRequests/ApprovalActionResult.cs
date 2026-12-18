namespace GitlabMCP.Contracts.MergeRequests;

/// <summary>The narrower result of a single approve/unapprove action (just the approvers view, no rule state).</summary>
public sealed record ApprovalActionResult(
    bool? Approved,
    bool? UserHasApproved,
    bool? UserCanApprove,
    IReadOnlyList<string> ApprovedBy);