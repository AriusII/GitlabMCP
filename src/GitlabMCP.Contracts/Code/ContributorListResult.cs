namespace GitlabMCP.Contracts.Code;

public sealed record ContributorListResult(IReadOnlyList<ContributorSummary> Contributors, bool Truncated);