namespace GitlabMCP.Contracts.Cicd;

public sealed record JobArtifactEntryListResult(IReadOnlyList<JobArtifactEntrySummary> Entries, bool Truncated);