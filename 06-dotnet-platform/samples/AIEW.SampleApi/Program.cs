using AIEW.BuildingBlocks.Exceptions;
using AIEW.BuildingBlocks.Logging;
using AIEW.BuildingBlocks.Telemetry;
using AIEW.BuildingBlocks.Resilience;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddAiewLogging();

builder.Services.AddAiewObservability("AIEW.SampleApi");
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services
    .AddHttpClient("MyResilientClient")
    .AddAiewStandardResilience();

var app = builder.Build();

app.UseExceptionHandler();

// Register correlation ID middleware
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.MapGet("/diagnostics", () =>
{
    using var activity = AiewActivitySource.Instance.StartActivity(
        "AIEW.SampleApi.ProcessDiagnostics");

    activity?.SetTag("operation.type", "diagnostics");
    activity?.SetTag("application.name", "AIEW.SampleApi");

    return Results.Ok(new
    {
        Message = "Custom tracing is working.",
        TraceId = activity?.TraceId.ToString()
    });
});

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Status = "Healthy",
        Timestamp = DateTime.UtcNow
    });
});

app.MapGet("/resilience-test", async (
    IHttpClientFactory httpClientFactory,
    CancellationToken cancellationToken) =>
{
    var client = httpClientFactory.CreateClient(
        "AIEW.ResilientClient");

    try
    {
        var response = await client.GetAsync(
            "https://httpbin.org/status/200",
            cancellationToken);

        return Results.Ok(new
        {
            StatusCode = (int)response.StatusCode,
            Message = "Resilient HTTP request completed."
        });
    }
    catch (HttpRequestException exception)
    {
        return Results.Problem(
            title: "External HTTP request failed.",
            detail: exception.Message,
            statusCode: StatusCodes.Status502BadGateway);
    }
});

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        Application = "AIEW Sample API",
        Message = "API is running successfully."
    });
});

app.Run();
