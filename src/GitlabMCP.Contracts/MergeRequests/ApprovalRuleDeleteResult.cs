namespace GitlabMCP.Contracts.MergeRequests;

/// <summary>
///     Result of <c>gitlab_delete_approval_rule</c>. No GitLab-authored string in the payload -- returned bare, not
///     wrapped.
/// </summary>
public sealed record ApprovalRuleDeleteResult(bool Deleted);