namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar confirmation of a usage-event tracking call -- never wrapped.</summary>
public sealed record UsageEventsTrackResult(int Tracked);