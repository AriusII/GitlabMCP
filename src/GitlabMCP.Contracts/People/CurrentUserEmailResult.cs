namespace GitlabMCP.Contracts.People;

/// <summary>
///     Covers all three branches of <c>gitlab_manage_current_user_email</c>: <see cref="Emails" />/
///     <see cref="Truncated" /> for "list", <see cref="Email" /> for "add", <see cref="DeletedEmailId" /> for
///     "delete" — the unused fields for whichever branch ran are left null, the same discriminated shape
///     <see cref="AccessRequestReviewResult" /> already uses.
/// </summary>
public sealed record CurrentUserEmailResult(
    string Action,
    IReadOnlyList<EmailSummary>? Emails,
    bool Truncated,
    EmailSummary? Email,
    long? DeletedEmailId);