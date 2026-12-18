namespace GitlabMCP.Contracts.Code;

public sealed record ProtectedBranchListResult(IReadOnlyList<ProtectedBranchSummary> Branches, bool Truncated);