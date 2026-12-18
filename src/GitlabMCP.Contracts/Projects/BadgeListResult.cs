namespace GitlabMCP.Contracts.Projects;

public sealed record BadgeListResult(IReadOnlyList<BadgeSummary> Badges, bool Truncated);