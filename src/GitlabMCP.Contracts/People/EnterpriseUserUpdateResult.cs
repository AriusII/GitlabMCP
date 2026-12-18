namespace GitlabMCP.Contracts.People;

public sealed record EnterpriseUserUpdateResult(
    long Id,
    string? Username,
    string? Name,
    string? State,
    string? WebUrl,
    int? ProjectsLimit,
    bool? CanCreateGroup);