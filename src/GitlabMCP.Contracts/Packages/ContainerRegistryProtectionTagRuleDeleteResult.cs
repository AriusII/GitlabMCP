namespace GitlabMCP.Contracts.Packages;

/// <summary>All-scalar confirmation of a delete — no GitLab-authored string, so the tool returns this bare (unwrapped).</summary>
public sealed record ContainerRegistryProtectionTagRuleDeleteResult(long RuleId, bool Deleted);