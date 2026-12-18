namespace GitlabMCP.Contracts.Admin;

/// <summary>Instance-wide entity counts. Every field is a server-computed count -- never wrapped.</summary>
public sealed record InstanceStatisticsSummary(
    int? Forks,
    int? Issues,
    int? MergeRequests,
    int? Notes,
    int? Snippets,
    int? SshKeys,
    int? Milestones,
    int? Users,
    int? Projects,
    int? Groups,
    int? ActiveUsers);