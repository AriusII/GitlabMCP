namespace GitlabMCP.Contracts.Planning;

public sealed record MilestoneListResult(IReadOnlyList<MilestoneSummary> Milestones, bool Truncated);