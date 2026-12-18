namespace GitlabMCP.Startup;

internal static class EndpointMappingExtensions
{
    public static WebApplication MapGitLabEndpoints(this WebApplication app)
    {
        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = WriteHealthResponse
        });
        app.MapMcp();

        return app;
    }

    private static Task WriteHealthResponse(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";
        return context.Response.WriteAsync(
            report.Status == HealthStatus.Healthy ? """{"status":"Healthy"}""" : """{"status":"Unhealthy"}""");
    }
}
