namespace GitlabMCP.Contracts.Packages;

public sealed record PackageProtectionRuleListResult(IReadOnlyList<PackageProtectionRuleSummary> Rules, bool Truncated);