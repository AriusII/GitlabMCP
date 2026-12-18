namespace GitlabMCP.Contracts.People;

public sealed record GpgKeyListResult(IReadOnlyList<GpgKeySummary> Keys, bool Truncated);