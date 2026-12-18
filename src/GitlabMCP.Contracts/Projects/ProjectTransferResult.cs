namespace GitlabMCP.Contracts.Projects;

public sealed record ProjectTransferResult(
    ProjectSummary? TransferredTo,
    IReadOnlyList<RelatedGroupSummary> CandidateNamespaces,
    bool Truncated);