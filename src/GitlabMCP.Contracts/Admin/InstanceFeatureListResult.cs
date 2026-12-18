namespace GitlabMCP.Contracts.Admin;

public sealed record InstanceFeatureListResult(IReadOnlyList<InstanceFeatureSummary> Features, bool Truncated);