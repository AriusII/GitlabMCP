namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar confirmation that a webhook delivery was resent -- never wrapped.</summary>
public sealed record HookDeliveryResendResult(bool Resent);