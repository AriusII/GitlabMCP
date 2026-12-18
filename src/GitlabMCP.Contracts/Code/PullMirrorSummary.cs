namespace GitlabMCP.Contracts.Code;

/// <summary>
///     A project's pull-mirror configuration (<c>gitlab_get_pull_mirror</c>). <c>Url</c> is the mirror source
///     as GitLab itself returns it: GitLab redacts embedded basic-auth credentials in this field before
///     answering the API, so this is not a raw-secret exposure, but it still carries a GitLab-configured
///     string — wrap regardless.
/// </summary>
public sealed record PullMirrorSummary(
    long Id,
    string? UpdateStatus,
    string? Url,
    string? LastError,
    DateTimeOffset? LastUpdateAt,
    DateTimeOffset? LastSuccessfulUpdateAt,
    bool? Enabled,
    bool? OnlyMirrorProtectedBranches);