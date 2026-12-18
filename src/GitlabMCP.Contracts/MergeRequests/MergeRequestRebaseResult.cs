namespace GitlabMCP.Contracts.MergeRequests;

/// <summary>
///     Result of queuing a rebase. <c>MergeError</c> is GitLab-authored free text when the rebase failed -- tools
///     returning this wrap via <see cref="GitLabContent" />.
/// </summary>
public sealed record MergeRequestRebaseResult(bool? RebaseInProgress, string? MergeError);