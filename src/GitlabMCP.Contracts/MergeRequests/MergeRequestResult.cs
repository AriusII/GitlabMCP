namespace GitlabMCP.Contracts.MergeRequests;

/// <summary>
///     Fuller projection returned by create/update, which includes the description the caller just set.
///     <see cref="Description" /> is capped (see <c>MergeRequestMapper.MaxDescriptionPreviewChars</c>) --
///     GitLab imposes no meaningfully small bound on a merge request description's length (up to
///     ~1,048,576 characters), so a single large description could otherwise fill the caller's context
///     budget on its own; <see cref="DescriptionTruncated" /> reports whether it was cut.
/// </summary>
public sealed record MergeRequestResult(
    long Iid,
    string? Title,
    string? Description,
    bool DescriptionTruncated,
    string? State,
    string? SourceBranch,
    string? TargetBranch,
    IReadOnlyList<string> Labels,
    bool? Draft,
    string? MergeStatus,
    string? WebUrl);