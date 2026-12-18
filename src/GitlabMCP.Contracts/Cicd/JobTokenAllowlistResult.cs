namespace GitlabMCP.Contracts.Cicd;

public sealed record JobTokenAllowlistResult(string Kind, IReadOnlyList<AllowlistEntrySummary> Entries, bool Truncated);