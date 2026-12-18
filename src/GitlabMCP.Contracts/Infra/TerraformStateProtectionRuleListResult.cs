namespace GitlabMCP.Contracts.Infra;

public sealed record TerraformStateProtectionRuleListResult(
    IReadOnlyList<TerraformStateProtectionRuleSummary> Rules,
    bool Truncated);