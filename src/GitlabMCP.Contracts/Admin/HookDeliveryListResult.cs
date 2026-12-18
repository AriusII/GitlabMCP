namespace GitlabMCP.Contracts.Admin;

public sealed record HookDeliveryListResult(IReadOnlyList<HookDeliverySummary> Deliveries, bool Truncated);