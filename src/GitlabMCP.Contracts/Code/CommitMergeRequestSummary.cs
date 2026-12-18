namespace GitlabMCP.Contracts.Code;

/// <summary>One merge request a commit belongs to, from <c>gitlab_list_commit_merge_requests</c>.</summary>
public sealed record CommitMergeRequestSummary(
    long Iid,
    string? Title,
    string? State,
    string? SourceBranch,
    string? TargetBranch,
    string? WebUrl);