namespace GitlabMCP.Contracts.Projects;

public sealed record StorageMoveListResult(IReadOnlyList<StorageMoveSummary> Moves, bool Truncated);