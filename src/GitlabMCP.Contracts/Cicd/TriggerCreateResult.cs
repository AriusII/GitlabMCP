namespace GitlabMCP.Contracts.Cicd;

/// <summary>Result of <c>gitlab_create_trigger</c> — the only tool in this domain allowed to carry the trigger token.</summary>
public sealed record TriggerCreateResult(
    long Id,
    string? Token,
    string? Description,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    DateTimeOffset? ExpiresAt,
    string? OwnerUsername);