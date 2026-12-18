namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Pipeline trigger token projections (domain "cicd"). <see cref="TriggerSummary" /> (the list shape)
///     never carries <c>GitLab.Client.Models.GitLabTrigger.Token</c> — CLAUDE.md rule 5 names
///     <c>Trigger.Token</c> explicitly on the closed secret-field list. <see cref="TriggerCreateResult" /> is
///     the one deliberate exception rule 5 allows: the catalog's own purpose text for
///     <c>gitlab_create_trigger</c> says "its value is only ever shown in full at creation", so the create
///     tool alone carries it.
/// </summary>
public sealed record TriggerSummary(
    long Id,
    string? Description,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    DateTimeOffset? LastUsed,
    DateTimeOffset? ExpiresAt,
    string? OwnerUsername);