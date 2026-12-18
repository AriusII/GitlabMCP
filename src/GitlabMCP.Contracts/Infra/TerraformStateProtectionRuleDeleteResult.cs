namespace GitlabMCP.Contracts.Infra;

public sealed record TerraformStateProtectionRuleDeleteResult(long RuleId, bool Deleted);