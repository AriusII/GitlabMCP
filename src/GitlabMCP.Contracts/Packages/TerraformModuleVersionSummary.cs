namespace GitlabMCP.Contracts.Packages;

/// <summary>One published version of a Terraform module, from the registry protocol's version list.</summary>
public sealed record TerraformModuleVersionSummary(string? Version, int SubmoduleCount);