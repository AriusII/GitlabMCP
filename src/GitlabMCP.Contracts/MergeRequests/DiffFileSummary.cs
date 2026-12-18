namespace GitlabMCP.Contracts.MergeRequests;

/// <summary>
///     One file's diff within a merge request. <c>Diff</c> is capped per-file so a handful of large files cannot fill
///     the model's context window on their own -- <see cref="DiffTruncated" /> reports that case. Separately, GitLab
///     itself can suppress a file's diff body server-side for being oversized (its <c>too_large</c>/<c>collapsed</c>
///     flags); <see cref="DiffSuppressed" /> reports that case so it is never confused with a file that genuinely has
///     no changes.
/// </summary>
public sealed record DiffFileSummary(
    string? OldPath,
    string? NewPath,
    bool? NewFile,
    bool? RenamedFile,
    bool? DeletedFile,
    string? Diff,
    bool DiffTruncated,
    bool DiffSuppressed);