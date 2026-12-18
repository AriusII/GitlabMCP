namespace GitlabMCP.Contracts.People;

public sealed record EmailSummary(long Id, string? Email, DateTimeOffset? ConfirmedAt);