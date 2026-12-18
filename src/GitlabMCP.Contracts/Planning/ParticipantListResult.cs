namespace GitlabMCP.Contracts.Planning;

public sealed record ParticipantListResult(IReadOnlyList<ParticipantSummary> Participants, bool Truncated);