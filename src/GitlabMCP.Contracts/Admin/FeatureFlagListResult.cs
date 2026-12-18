namespace GitlabMCP.Contracts.Admin;

public sealed record FeatureFlagListResult(IReadOnlyList<FeatureFlagSummary> Flags, bool Truncated);