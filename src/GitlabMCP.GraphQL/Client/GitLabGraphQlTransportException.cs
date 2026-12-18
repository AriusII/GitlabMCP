namespace GitlabMCP.GraphQL.Client;

public sealed class GitLabGraphQlTransportException(string message, Exception inner)
    : GitLabGraphQlException(message, inner);