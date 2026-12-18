namespace GitlabMCP.Contracts.Deploy;

public sealed record PagesDomainListResult(IReadOnlyList<PagesDomainSummary> Domains, bool Truncated);