namespace GitlabMCP.Contracts.Cicd;

public sealed record TriggerListResult(IReadOnlyList<TriggerSummary> Triggers, bool Truncated);