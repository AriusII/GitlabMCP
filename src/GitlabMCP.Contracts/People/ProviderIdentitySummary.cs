namespace GitlabMCP.Contracts.People;

public sealed record ProviderIdentitySummary(string? ExternUid, long? UserId, bool? Active);