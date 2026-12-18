namespace GitlabMCP.Contracts.Code;

/// <summary>
///     One run of contiguous lines sharing a commit, from <c>gitlab_get_file_blame</c>.
///     <see cref="Lines" /> is capped independently per range — omitting rangeStart/rangeEnd blames the
///     whole file, and a single contiguous run under one old commit can span the entire file.
/// </summary>
public sealed record BlameRangeSummary(
    string? CommitId,
    string? AuthorName,
    string? AuthorEmail,
    DateTimeOffset? AuthoredDate,
    string? CommitMessage,
    IReadOnlyList<string> Lines,
    bool LinesTruncated);