using System.Text.Json;
using GitlabMCP.GraphQL.Operations.WorkItems;
using GitlabMCP.GraphQL.Serialization;

namespace GitlabMCP.Tests.GraphQL;

public sealed class WorkItemWidgetEntryTests
{
    [Fact]
    public void WidgetConnections_ParseLabelsAndAssignees()
    {
        const string json = """
                            [
                              {
                                "type": "LABELS",
                                "labels": {
                                  "nodes": [
                                    { "id": "gid://gitlab/Label/1", "title": "bug", "color": "#ff0000" }
                                  ]
                                }
                              },
                              {
                                "type": "ASSIGNEES",
                                "assignees": {
                                  "nodes": [
                                    { "id": "gid://gitlab/User/2", "username": "octocat", "name": "Octocat" }
                                  ]
                                }
                              }
                            ]
                            """;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            TypeInfoResolver = GitLabGraphQlJsonContext.Default
        };
        var widgets = JsonSerializer.Deserialize<IReadOnlyList<WorkItemWidgetEntry>>(json, options);

        Assert.NotNull(widgets);
        var labels = widgets[0].Labels;
        Assert.NotNull(labels);
        Assert.NotNull(labels!.Nodes);
        var labelNodes = labels.Nodes!;
        Assert.NotEmpty(labelNodes);
        Assert.Equal("bug", labelNodes[0].Title);
        var assignees = widgets[1].Assignees;
        Assert.NotNull(assignees);
        Assert.NotNull(assignees!.Nodes);
        var assigneeNodes = assignees.Nodes!;
        Assert.NotEmpty(assigneeNodes);
        Assert.Equal("octocat", assigneeNodes[0].Username);
    }
}
