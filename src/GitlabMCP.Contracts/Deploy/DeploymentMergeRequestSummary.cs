namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     A merge request associated with a deployment, projected independently of the
///     merge-requests domain's own records to keep this domain self-contained. Title/branch names are
///     GitLab-authored text, so the tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record DeploymentMergeRequestSummary(
    long Iid,
    string? Title,
    string? State,
    string? SourceBranch,
    string? TargetBranch,
    string? WebUrl);