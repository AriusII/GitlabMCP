namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Combined counters behind <c>gitlab_get_group_activity_summary</c> — one call each to
///     <c>GetGroupActivityIssuesCountAsync</c>/<c>GetGroupActivityMergeRequestsCountAsync</c>/
///     <c>GetGroupActivityNewMembersCountAsync</c>, merged into one result. <see cref="GroupPath" /> is the
///     caller's own input, echoed back (not GitLab-authored); every other field is a plain count. No
///     GitLab-authored string reaches this record, so the tool returns it bare rather than through
///     <see cref="GitLabContent" /> (DEC-007's all-scalar exception).
/// </summary>
public sealed record GroupActivitySummaryResult(
    string GroupPath,
    int IssuesCount,
    int MergeRequestsCount,
    int NewMembersCount);