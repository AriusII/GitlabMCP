namespace GitlabMCP.Contracts.People;

public sealed record ProviderIdentityListResult(IReadOnlyList<ProviderIdentitySummary> Identities, bool Truncated);