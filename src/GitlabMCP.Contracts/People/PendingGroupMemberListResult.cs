namespace GitlabMCP.Contracts.People;

public sealed record PendingGroupMemberListResult(IReadOnlyList<PendingGroupMemberSummary> Members, bool Truncated);