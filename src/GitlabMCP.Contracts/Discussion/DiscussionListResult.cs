namespace GitlabMCP.Contracts.Discussion;

public sealed record DiscussionListResult(IReadOnlyList<DiscussionSummary> Discussions, bool Truncated);