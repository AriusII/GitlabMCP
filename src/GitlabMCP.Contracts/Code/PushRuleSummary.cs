namespace GitlabMCP.Contracts.Code;

/// <summary>
///     A project's push rule (<c>gitlab_get_push_rule</c>). The regex/email/filename fields are project
///     configuration set by a maintainer — GitLab-sourced text, not server-computed — so this still wraps.
/// </summary>
public sealed record PushRuleSummary(
    long Id,
    string? CommitMessageRegex,
    string? CommitMessageNegativeRegex,
    string? BranchNameRegex,
    bool? DenyDeleteTag,
    bool? MemberCheck,
    bool? PreventSecrets,
    string? AuthorEmailRegex,
    string? FileNameRegex,
    int? MaxFileSize,
    bool? CommitCommitterCheck,
    bool? CommitCommitterNameCheck,
    bool? RejectUnsignedCommits,
    bool? RejectNonDcoCommits);