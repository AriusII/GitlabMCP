namespace GitlabMCP.Contracts.Code;

/// <summary>
///     One file's diff, from <c>gitlab_get_commit_diff</c> or <c>gitlab_compare_refs</c>.
///     <see cref="DiffSummary.Diff" /> is truncated independently of the list-level limit — a single
///     file's unified diff can fill a context window on its own.
/// </summary>
public sealed record DiffSummary(
    string? OldPath,
    string? NewPath,
    bool? NewFile,
    bool? RenamedFile,
    bool? DeletedFile,
    string? Diff,
    bool DiffTruncated);