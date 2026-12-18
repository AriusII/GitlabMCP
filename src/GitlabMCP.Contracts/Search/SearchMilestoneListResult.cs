namespace GitlabMCP.Contracts.Search;

public sealed record SearchMilestoneListResult(IReadOnlyList<SearchMilestoneSummary> Milestones, bool Truncated);