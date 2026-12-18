namespace GitlabMCP.Contracts.Code;

public sealed record BranchListResult(IReadOnlyList<BranchSummary> Branches, bool Truncated);