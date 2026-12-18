namespace GitlabMCP.Contracts.Projects;

public sealed record GroupTransferResult(
    GroupSummary? TransferredTo,
    IReadOnlyList<RelatedGroupSummary> CandidateParents,
    bool Truncated);