namespace GitlabMCP.Contracts.MergeRequests;

/// <summary>
///     Project-scoped approval policy switches. <c>Approvers</c>/<c>ApproverGroups</c> are projected to
///     usernames/full paths only — never the underlying <c>GitLabGroup</c> (which carries <c>RunnersToken</c>).
/// </summary>
public sealed record ApprovalConfigurationResult(
    IReadOnlyList<string> Approvers,
    IReadOnlyList<string> ApproverGroups,
    int? ApprovalsBeforeMerge,
    bool? ResetApprovalsOnPush,
    bool? SelectiveCodeOwnerRemovals,
    bool? DisableOverridingApproversPerMergeRequest,
    bool? MergeRequestsAuthorApproval,
    bool? MergeRequestsDisableCommittersApproval,
    bool? RequirePasswordToApprove,
    bool? RequireReauthenticationToApprove);