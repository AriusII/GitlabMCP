namespace GitlabMCP.Contracts.Packages;

public sealed record ContainerRegistryProtectionTagRuleListResult(
    IReadOnlyList<ContainerRegistryProtectionTagRuleSummary> Rules,
    bool Truncated);