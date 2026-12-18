namespace GitlabMCP.Contracts.Lifecycle;

public sealed record JiraForgeSubscriptionListResult(
    IReadOnlyList<JiraForgeSubscriptionSummary> Subscriptions,
    bool Truncated);