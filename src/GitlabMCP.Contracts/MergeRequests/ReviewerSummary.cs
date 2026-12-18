namespace GitlabMCP.Contracts.MergeRequests;

public sealed record ReviewerSummary(string? Username, string? Name, string? State);