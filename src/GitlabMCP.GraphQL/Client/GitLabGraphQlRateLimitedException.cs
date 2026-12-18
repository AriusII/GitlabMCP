namespace GitlabMCP.GraphQL.Client;

public sealed class GitLabGraphQlRateLimitedException(TimeSpan? retryAfter, string message)
    : GitLabGraphQlException(message)
{
    public TimeSpan? RetryAfter { get; } = retryAfter;
}