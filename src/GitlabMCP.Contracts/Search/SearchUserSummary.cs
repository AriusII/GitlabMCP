namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabUser</c> as returned by <c>ISearchClient</c>'s user
///     search. Username/Name are GLOBAL, self-service GitLab-authored fields (mcp-untrusted-content's field
///     inventory — anyone can register and set them), so every tool returning this wraps via
///     <see cref="GitLabContent" />. Deliberately excludes Email/CommitEmail/Identities/IsAdmin/Note/
///     CustomAttributes and every other field on <c>mcp-untrusted-content</c> Step 3's banned list.
/// </summary>
public sealed record SearchUserSummary(
    long Id,
    string? Username,
    string? Name,
    string? State,
    string? WebUrl);