namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Confirms <c>gitlab_clear_active_context_dead_queue</c> ran. GitLab's <c>ClearDeadQueueAsync</c>
///     answers with no response body (a bare <c>Task</c>), so there is no GitLab-authored field to project
///     here — a bare (non-wrapped) record is correct per DEC-007.
/// </summary>
public sealed record ActiveContextDeadQueueClearResult(bool Cleared);