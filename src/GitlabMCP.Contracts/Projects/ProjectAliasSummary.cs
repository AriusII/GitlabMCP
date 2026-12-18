namespace GitlabMCP.Contracts.Projects;

public sealed record ProjectAliasSummary(long Id, long ProjectId, string? Name);