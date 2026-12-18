namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar confirmation that a pending migration was marked applied -- never wrapped.</summary>
public sealed record MigrationMarkAppliedResult(bool Applied);