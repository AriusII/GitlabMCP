namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     One module entry from <c>GitLabTerraformModuleVersionList.Modules</c> — the registry protocol wraps a
///     single module's version list in a one-element array by convention. <see cref="SourceUrl" /> is
///     GitLab/publisher-authored, so every tool returning this wraps via <see cref="GitlabMCP.Contracts.GitLabContent" />.
/// </summary>
public sealed record TerraformModuleEntrySummary(
    string? SourceUrl,
    IReadOnlyList<TerraformModuleVersionSummary> Versions,
    bool VersionsTruncated);