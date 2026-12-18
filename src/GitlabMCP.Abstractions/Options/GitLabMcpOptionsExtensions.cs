using GitlabMCP.Abstractions.Profiles;

namespace GitlabMCP.Abstractions.Options;

public static class GitLabMcpOptionsExtensions
{
    extension(GitLabMcpOptions options)
    {
        /// <summary>
        ///     DEC-004's exact contract: absent -> Maintainer; present-but-invalid is already blocked at startup
        ///     by <c>ValidateOnStart</c> (see the host's <c>Program.cs</c>), so
        ///     <see cref="Enum.Parse{TEnum}(string, bool)" /> here is safe by construction.
        /// </summary>
        public McpProfile ResolveProfile()
        {
            return string.IsNullOrWhiteSpace(options.Profile)
                ? McpProfile.Maintainer
                : Enum.Parse<McpProfile>(options.Profile, true);
        }

        /// <summary>
        ///     The image's own release version, or <c>"dev"</c> outside a released container (see
        ///     <see cref="GitLabMcpOptions.Version" />).
        /// </summary>
        public string ResolveVersion()
        {
            return string.IsNullOrWhiteSpace(options.Version) ? "dev" : options.Version;
        }
    }
}