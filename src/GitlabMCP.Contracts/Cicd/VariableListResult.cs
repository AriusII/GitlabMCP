namespace GitlabMCP.Contracts.Cicd;

public sealed record VariableListResult(IReadOnlyList<VariableSummary> Variables, bool Truncated);