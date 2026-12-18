namespace GitlabMCP.Contracts.Packages;

public sealed record DebianDistributionListResult(
    IReadOnlyList<DebianDistributionSummary> Distributions,
    bool Truncated);