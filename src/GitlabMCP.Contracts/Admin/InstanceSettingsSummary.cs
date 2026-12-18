namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     The instance-wide application settings (<c>GET</c>/<c>PUT /application/settings</c>). GitLab's own
///     OpenAPI spec types nearly every member of this response as a bare string, including fields that are
///     booleans or integers on the write side -- <c>GitLab.Client.Models.GitLabApplicationSettings</c>'s own
///     docstring explains why, so every field here is <c>string?</c> to match. Every field the model exposes
///     is included <b>except</b> two secret-shaped ones: the Akismet API key and the static-objects
///     external-storage auth token (rule 5 -- neither is ever projected).
/// </summary>
public sealed record InstanceSettingsSummary(
    string? Id,
    string? PerformanceBarAllowedGroupId,
    string? AbuseNotificationEmail,
    string? AdminMode,
    string? AfterSignOutPath,
    string? AfterSignUpText,
    string? AkismetEnabled,
    string? AllowLocalRequestsFromWebHooksAndServices,
    string? AllowLocalRequestsFromSystemHooks,
    string? AllowPossibleSpam,
    string? DnsRebindingProtectionEnabled,
    string? ArchiveBuildsInHumanReadable,
    string? AssetProxyEnabled,
    string? AssetProxyUrl,
    string? AssetProxyAllowlist,
    string? StaticObjectsExternalStorageUrl,
    string? AuthnDataRetentionCleanupEnabled,
    string? AuthorizedKeysEnabled,
    string? AutoDevopsEnabled,
    string? AutoDevopsDomain,
    string? AutocompleteUsersLimit,
    string? AutocompleteUsersUnauthenticatedLimit,
    string? AllowBypassPlaceholderConfirmation,
    string? CiDeletePipelinesInSecondsLimitHumanReadable,
    string? CiJobLiveTraceEnabled,
    string? CiPartitionsInSecondsLimitHumanReadable,
    string? ConcurrentGithubImportJobsLimit,
    string? ConcurrentBitbucketImportJobsLimit,
    string? ConcurrentBitbucketServerImportJobsLimit,
    string? ConcurrentPullRequestImportJobsLimit,
    string? ImportJobsConcurrencyLimit,
    string? ContainerExpirationPoliciesEnableHistoricEntries,
    string? ContainerRegistryExpirationPoliciesCaching,
    string? ContainerRegistryTokenExpireDelay,
    string? OauthAccessTokenExpiresIn,
    string? DecompressArchiveFileTimeout,
    string? DefaultArtifactsExpireIn,
    string? DefaultBranchName,
    string? DefaultBranchProtection,
    string? DefaultBranchProtectionDefaults,
    string? DefaultCiConfigPath,
    string? DefaultGroupVisibility,
    string? DefaultPreferredLanguage,
    string? DefaultProjectCreation,
    string? DefaultProjectVisibility,
    string? DefaultProjectsLimit,
    string? DefaultSnippetVisibility,
    string? DefaultSyntaxHighlightingTheme);