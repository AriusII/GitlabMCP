namespace GitlabMCP.Contracts.Admin;

public sealed record InstanceFeatureDefinitionListResult(
    IReadOnlyList<InstanceFeatureDefinitionSummary> Definitions,
    bool Truncated);