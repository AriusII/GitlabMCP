namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     Fuller single-package projection (<c>GitLabPackage</c>) returned by <c>gitlab_get_package</c> —
///     adds creator/download/pipeline-provenance fields on top of <see cref="PackageSummary" />. Every
///     string here is GitLab-authored, so the tool returning this wraps via
///     <see cref="GitlabMCP.Contracts.GitLabContent" />.
/// </summary>
public sealed record PackageDetail(
    long Id,
    string? Name,
    string? Version,
    string? PackageType,
    string? Status,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? LastDownloadedAt,
    long? CreatorId,
    long? ProjectId,
    string? ProjectPath,
    string? Tags,
    long? PipelineId,
    string? PipelineStatus,
    string? PipelineRef);