namespace GitlabMCP.Contracts.Projects;

public sealed record CiConfigMergeRequestResult(
    long Iid,
    long? ProjectId,
    string? Title,
    string? State,
    string? SourceBranch,
    string? TargetBranch,
    string? WebUrl);