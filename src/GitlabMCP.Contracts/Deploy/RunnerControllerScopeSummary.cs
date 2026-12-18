namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     A runner controller's scope entry — <see cref="RunnerId" /> null means the instance-wide scope,
///     otherwise the id of one runner it governs. Every field is a non-string scalar (an id or a
///     timestamp), so the tools returning these declare the bare record directly rather than
///     <see cref="GitLabContent.Wrap{T}" /> — mcp-tool-authoring's one carve-out for an all-scalar payload.
/// </summary>
public sealed record RunnerControllerScopeSummary(long? RunnerId, DateTimeOffset? CreatedAt, DateTimeOffset? UpdatedAt);