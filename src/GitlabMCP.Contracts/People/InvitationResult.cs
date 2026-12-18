namespace GitlabMCP.Contracts.People;

/// <summary>
///     <c>GitLabInvitation.InviteToken</c> is never projected — it is a bearer credential for accepting the
///     invitation and matches the CLAUDE.md "anything named <c>*Token</c>" ban.
/// </summary>
public sealed record InvitationResult(
    int? AccessLevel,
    string? InviteEmail,
    string? UserName,
    string? CreatedByName,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ExpiresAt);