namespace GitlabMCP.Contracts.Packages;

public sealed record TerraformModuleVersionListResult(
    IReadOnlyList<TerraformModuleEntrySummary> Modules,
    bool Truncated);