namespace GitlabMCP.Contracts.Infra;

public sealed record TerraformStateProtectionRuleSummary(
    long Id,
    long? ProjectId,
    string? StateName,
    string? MinimumAccessLevelForWrite,
    string? AllowedFrom);