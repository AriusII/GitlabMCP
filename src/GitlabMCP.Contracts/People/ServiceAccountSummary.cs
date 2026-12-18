namespace GitlabMCP.Contracts.People;

/// <summary>
///     <c>Email</c>/<c>UnconfirmedEmail</c> are deliberately omitted even though <c>GitLabServiceAccount</c>
///     is not the <c>GitLabUser</c> type the CLAUDE.md ban names explicitly — a bot account's mailbox is
///     still PII-shaped, so this record treats it the same way. <c>PublicEmail</c> is kept: it is the field
///     GitLab itself calls out as opted-in-public.
/// </summary>
public sealed record ServiceAccountSummary(long Id, string? Username, string? Name, string? PublicEmail);