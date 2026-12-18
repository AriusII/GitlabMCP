namespace GitlabMCP.Contracts.Deploy;

/// <summary>Confirms one release asset link was deleted. All-scalar bare-record result.</summary>
public sealed record ReleaseLinkDeleteResult(long LinkId, bool Deleted);