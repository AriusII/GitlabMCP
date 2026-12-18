namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Projection of <c>GitLab.Client.Models.GitLabUserAgentDetail</c> — the user-agent/IP/spam-check details
///     GitLab recorded against a snippet, for abuse investigation. <see cref="UserAgent" />/<see cref="IpAddress" />
///     are GitLab-recorded but attacker-controlled (whatever the submitting client sent), so every tool
///     returning this wraps via <see cref="GitLabContent" />. Administrator-only per the library's own remark;
///     a non-admin token gets a 404. <see cref="SnippetId" /> is the caller's own input, echoed back.
/// </summary>
public sealed record SnippetUserAgentDetailSummary(
    long SnippetId,
    string? UserAgent,
    string? IpAddress,
    bool? AkismetSubmitted);