using GitlabMCP.GraphQL.Models;

namespace GitlabMCP.GraphQL.Client;

public interface IGitLabGraphQlClient
{
    Task<GraphQlResponse<TData>> ExecuteAsync<TVariables, TData>(
        GraphQlRequest<TVariables> request, CancellationToken cancellationToken);
}