using GitlabMCP.Abstractions.Options;

namespace GitlabMCP.Options;

/// <summary>
///     Generates an <see cref="IValidateOptions{TOptions}" /> validator from
///     <see cref="GitLabMcpOptions" /> DataAnnotations.
/// </summary>
[OptionsValidator]
public sealed partial class ValidateGitLabMcpOptions : IValidateOptions<GitLabMcpOptions>;