namespace GitlabMCP.Contracts.Infra;

public sealed record AttestationListResult(IReadOnlyList<AttestationSummary> Attestations, bool Truncated);