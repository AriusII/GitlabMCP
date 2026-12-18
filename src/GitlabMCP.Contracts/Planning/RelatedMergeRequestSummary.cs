namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     A minimal projection of <c>GitLab.Client.Models.GitLabMergeRequest</c> for
///     <c>gitlab_list_issue_related_merge_requests</c>, never the 36-property library DTO.
/// </summary>
public sealed record RelatedMergeRequestSummary(
    long Iid,
    string? Title,
    string? State,
    string? SourceBranch,
    string? TargetBranch,
    string? Author,
    string? WebUrl);