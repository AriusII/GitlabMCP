namespace GitlabMCP.Contracts.Projects;

/// <summary>Flattens <c>GitLabNamespaceSubscription</c>'s three sub-objects (Plan/Usage/Billing) into one record.</summary>
public sealed record NamespaceSubscriptionResult(
    string? PlanCode,
    string? PlanName,
    bool? PlanTrial,
    bool? PlanAutoRenew,
    bool? PlanUpgradable,
    int? UsageSeatsInSubscription,
    int? UsageSeatsInUse,
    int? UsageMaxSeatsUsed,
    int? UsageSeatsOwed,
    DateOnly? BillingSubscriptionStartDate,
    DateOnly? BillingSubscriptionEndDate,
    DateOnly? BillingTrialEndsOn);