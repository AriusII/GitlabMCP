namespace GitlabMCP.Contracts.Lifecycle;

/// <summary>
///     All-scalar acknowledgement of a scheduled export — no GitLab-authored string, so the tool returns this bare
///     rather than through <see cref="GitLabContent" />.
/// </summary>
public sealed record ProjectExportScheduleResult(bool Scheduled);