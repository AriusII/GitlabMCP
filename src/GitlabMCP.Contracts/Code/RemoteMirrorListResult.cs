namespace GitlabMCP.Contracts.Code;

public sealed record RemoteMirrorListResult(IReadOnlyList<RemoteMirrorSummary> Mirrors, bool Truncated);