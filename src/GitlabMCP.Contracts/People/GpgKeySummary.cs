namespace GitlabMCP.Contracts.People;

public sealed record GpgKeySummary(long Id, string? Key, DateTimeOffset? CreatedAt);