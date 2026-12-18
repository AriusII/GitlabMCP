namespace GitlabMCP.Contracts.Admin;

public sealed record InstanceFeatureDefinitionSummary(
    string? Name,
    string? Type,
    string? Group,
    string? Milestone,
    string? IntendedToRolloutBy,
    bool? DefaultEnabled,
    bool? LogStateChanges,
    string? FeatureIssueUrl,
    string? IntroducedByUrl,
    string? RolloutIssueUrl);