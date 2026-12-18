namespace GitlabMCP.Contracts.Code;

/// <summary>Result of <c>gitlab_compare_refs</c>: the commits and diffs between two refs, each independently bounded.</summary>
public sealed record CompareResult(
    IReadOnlyList<CommitSummary> Commits,
    bool CommitsTruncated,
    IReadOnlyList<DiffSummary> Diffs,
    bool DiffsTruncated,
    bool? CompareTimeout,
    bool? CompareSameRef,
    string? WebUrl);