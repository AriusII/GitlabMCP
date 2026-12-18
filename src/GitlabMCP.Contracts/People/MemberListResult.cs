namespace GitlabMCP.Contracts.People;

public sealed record MemberListResult(IReadOnlyList<MemberSummary> Members, bool Truncated);