namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed class WorkItemStateJsonConverter()
    : JsonStringEnumConverter<WorkItemState>(JsonNamingPolicy.SnakeCaseUpper);