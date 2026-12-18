namespace GitlabMCP.Contracts.MergeRequests;

/// <summary>
///     Result of <c>gitlab_delete_merge_request</c>. No GitLab-authored string in the payload -- returned bare, not
///     wrapped.
/// </summary>
public sealed record MergeRequestDeleteResult(bool Deleted);