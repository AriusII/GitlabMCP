namespace GitlabMCP.Contracts.Projects;

public sealed record CustomAttributeListResult(IReadOnlyList<CustomAttributeSummary> Attributes, bool Truncated);