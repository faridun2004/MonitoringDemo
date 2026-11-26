using MonitoringDemo.Clients;
using MonitoringDemo.Metrics;
using MonitoringDemo.Middleware;
using MonitoringDemo.Services;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<CreditService>();
builder.Services.AddSingleton<CreditMetrics>();
builder.Services
    .AddOpenTelemetry()
    .ConfigureResource(resource =>
        resource.AddService("Monitoring.Api"))
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddSource("Monitoring.Api")
            .AddConsoleExporter();
    })
   .WithMetrics(metrics =>
   {
       metrics
           .AddAspNetCoreInstrumentation()
           .AddHttpClientInstrumentation()
           .AddMeter("Monitoring.Api")
           .AddPrometheusExporter();
   });

builder.Host.UseSerilog((context, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration);
});

builder.Services.AddHttpClient<CreditRiskClient>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7217");
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapPrometheusScrapingEndpoint();

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate =
        "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";

    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set(
            "UserAgent",
            httpContext.Request.Headers.UserAgent.ToString());

        diagnosticContext.Set(
            "ClientIP",
            httpContext.Connection.RemoteIpAddress?.ToString());
    };
});
app.MapGet("/credit", (
    int userId,
    decimal amount,
    CreditService creditService) =>
{
    var result = creditService.CreateCredit(userId, amount);

    return Results.Ok(result);
});

app.MapGet("/risk-score", async (
    int userId,
    bool simulateError) =>
{
    await Task.Delay(500);

    if (simulateError)
    {
        throw new InvalidOperationException(
            "Risk service failed to calculate risk score.");
    }

    return Results.Ok(new
    {
        UserId = userId,
        RiskScore = 25,
        Approved = true
    });
});

app.MapGet("/credit-check", async (
    int userId,
    bool simulateError,
    CreditRiskClient riskClient) =>
{
    var riskResult = await riskClient.GetRiskScoreAsync(
        userId,
        simulateError);

    return Results.Ok(new
    {
        UserId = userId,
        RiskResult = riskResult
    });
});

app.Run();
