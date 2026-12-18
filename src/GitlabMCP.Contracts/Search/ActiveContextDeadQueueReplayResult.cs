namespace GitlabMCP.Contracts.Search;

/// <summary>
///     Confirms <c>gitlab_replay_active_context_dead_queue</c> ran. <see cref="Queue" /> echoes back the
///     caller-supplied target queue name — it is the MCP request's own input, never text GitLab returned —
///     and GitLab's <c>ReplayDeadQueueAsync</c> answers with no response body (a bare <c>Task</c>), so a bare
///     (non-wrapped) record is correct per DEC-007.
/// </summary>
public sealed record ActiveContextDeadQueueReplayResult(string Queue, bool Replayed);