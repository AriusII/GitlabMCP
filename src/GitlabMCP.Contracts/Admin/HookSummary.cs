namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     A created/registered webhook (project, group or system scope -- the scope is implied by the tool and
///     carried in the envelope's <c>source</c>, not repeated here). <c>TokenPresent</c>/<c>SigningTokenPresent</c>
///     report only whether a secret was configured; GitLab never echoes the secret itself. Likewise
///     <see cref="UrlVariableKeys" />/<see cref="CustomHeaderKeys" /> carry only the configured names -- GitLab
///     itself never returns the values (see this file's header comment).
/// </summary>
public sealed record HookSummary(
    long Id,
    string? Url,
    string? Name,
    string? Description,
    IReadOnlyList<string> EnabledEvents,
    bool? TokenPresent,
    bool? SigningTokenPresent,
    IReadOnlyList<string> UrlVariableKeys,
    IReadOnlyList<string> CustomHeaderKeys,
    string? AlertStatus,
    DateTimeOffset? CreatedAt);