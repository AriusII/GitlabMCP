using GitlabMCP.Abstractions.Profiles;

namespace GitlabMCP.Profiles.Contracts;

/// <summary>One catalog row for a prompt or a resource (DEC-023) — no read/write axis applies to either.</summary>
public readonly record struct PrimitiveGrant(Grant Grant);