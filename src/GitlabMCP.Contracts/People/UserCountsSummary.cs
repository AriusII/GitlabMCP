namespace GitlabMCP.Contracts.People;

public sealed record UserCountsSummary(
    int? MergeRequests,
    int? AssignedIssues,
    int? AssignedMergeRequests,
    int? ReviewRequestedMergeRequests,
    int? Todos);