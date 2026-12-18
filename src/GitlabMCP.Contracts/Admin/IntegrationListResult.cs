namespace GitlabMCP.Contracts.Admin;

public sealed record IntegrationListResult(IReadOnlyList<IntegrationSummary> Integrations, bool Truncated);