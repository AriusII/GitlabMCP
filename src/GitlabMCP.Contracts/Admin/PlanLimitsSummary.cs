namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     A billing plan's resource limits (<c>GET</c>/<c>PUT /application/plan_limits</c>). Every field is a
///     server-computed count or byte size -- never wrapped. <c>LimitsHistory</c> (a per-limit change log) is
///     deliberately not projected: it is a nested, unbounded structure outside this tool surface's scope.
/// </summary>
public sealed record PlanLimitsSummary(
    long? CargoMaxFileSize,
    long? CiInstanceLevelVariables,
    long? CiPipelineSize,
    long? CiActiveJobs,
    long? CiProjectSubscriptions,
    long? CiPipelineSchedules,
    long? CiNeedsSizeLimit,
    long? CiRegisteredGroupRunners,
    long? CiRegisteredProjectRunners,
    long? ConanMaxFileSize,
    long? DotenvVariables,
    long? DotenvSize,
    long? EnforcementLimit,
    long? GenericPackagesMaxFileSize,
    long? HelmMaxFileSize,
    long? MavenMaxFileSize,
    long? NotificationLimit,
    long? NpmMaxFileSize,
    long? NugetMaxFileSize,
    long? PipelineHierarchySize,
    long? PypiMaxFileSize,
    long? ServiceDeskOutboundEmailsPerHour,
    long? ServiceDeskOutboundEmailsPerDay,
    long? TerraformModuleMaxFileSize,
    long? StorageSizeLimit,
    long? WebHookCalls,
    long? WebHookCallsLow,
    long? WebHookCallsMid,
    long? MaxPipelinesPerMergeTrain);