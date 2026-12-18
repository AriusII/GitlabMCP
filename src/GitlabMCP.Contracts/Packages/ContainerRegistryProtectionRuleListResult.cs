namespace GitlabMCP.Contracts.Packages;

public sealed record ContainerRegistryProtectionRuleListResult(
    IReadOnlyList<ContainerRegistryProtectionRuleSummary> Rules,
    bool Truncated);