namespace GitlabMCP.Contracts.Admin;

public sealed record AuditEventListResult(IReadOnlyList<AuditEventSummary> Events, bool Truncated);