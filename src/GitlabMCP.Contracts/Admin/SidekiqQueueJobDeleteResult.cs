namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar confirmation of a Sidekiq queue job delete -- never wrapped.</summary>
public sealed record SidekiqQueueJobDeleteResult(bool Deleted);