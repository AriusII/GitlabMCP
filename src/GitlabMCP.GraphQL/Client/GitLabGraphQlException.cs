namespace GitlabMCP.GraphQL.Client;

/// <summary>Parallel to <c>GitLabApiException</c> (REST) — feeds the same call-tool error-mapping filter (DEC-021).</summary>
public abstract class GitLabGraphQlException(string message, Exception? inner = null) : Exception(message, inner);