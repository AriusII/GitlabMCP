namespace GitlabMCP.Contracts.People;

/// <summary>
///     Shared by <c>gitlab_manage_current_user_status</c> and <c>gitlab_get_user_status</c> — both read a
///     <c>GitLabUserStatus</c>-shaped payload.
/// </summary>
public sealed record UserStatusResult(
    string? Emoji,
    string? Message,
    string? Availability,
    DateTimeOffset? ClearStatusAt);