using DiscordGather;
using DiscordGather.Data;
using DiscordGather.Hosted;
using DiscordGather.Services;
using DiscordGather.Services.Health;
using DiscordGather.Telemetry;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using NetCord;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Rest;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Services.ApplicationCommands;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

// Options
builder.Services.Configure<ServiceOptions>(builder.Configuration.GetSection("Service"));
builder.Services.Configure<BotOptions>(builder.Configuration.GetSection("Bot"));
builder.Services.Configure<PersistentSettings>(builder.Configuration.GetSection("PersistentSettings"));

// EF + NodaTime + Aspire enrichment
builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseNpgsql(builder.Configuration.GetConnectionString("Default"), npg => npg.UseNodaTime()));
builder.EnrichNpgsqlDbContext<AppDbContext>();

// Add NetCord services
var botCfg = builder.Configuration.GetSection("Bot").Get<BotOptions>() ?? new BotOptions();
builder.Services
    .AddDiscordGateway(x =>
    {
        x.Token = botCfg.Token;
        x.Intents = GatewayIntents.Guilds | GatewayIntents.GuildMessageReactions;
    })
    .AddDiscordRest(x => { x.Token = botCfg.Token; })
    .AddApplicationCommands<SlashCommandInteraction, SlashCommandContext>()
    .AddApplicationCommands<MessageCommandInteraction, MessageCommandContext>();

builder.Services.AddHttpClient();

// Health checks (db + discord)
builder.Services.AddSingleton<DiscordConnectionMonitor>();
builder.Services.AddHealthChecks()
    .AddCheck<DbHealthCheck>("db", tags: ["ready"])
    .AddCheck<DiscordHealthCheck>("discord", tags: ["ready"]);

// Telemetry
var svcName = builder.Configuration["Service:Name"] ?? "DiscordGather";
var svcVersion = builder.Configuration["Service:Version"] ?? "0.0.0";
var env = builder.Environment.EnvironmentName ?? "Development";
var resource = ResourceBuilder.CreateDefault()
    .AddService(svcName, serviceVersion: svcVersion)
    .AddAttributes([new KeyValuePair<string, object>("deployment.environment", env)]);

builder.Services.AddOpenTelemetry()
    .UseOtlpExporter()
    .WithTracing(t => t.AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddSource(AppTelemetry.ActivitySourceName)
        .SetResourceBuilder(resource)
        .AddOtlpExporter()
        .AddConsoleExporter())
    .WithMetrics(m => m.AddMeter(AppTelemetry.MeterName)
        .SetResourceBuilder(resource)
        .AddOtlpExporter()
        .AddConsoleExporter())
    .WithLogging(l => { },
        logging =>
        {
            logging.IncludeScopes = true;
            logging.ParseStateValues = true;
            logging.IncludeFormattedMessage = true;
            logging.SetResourceBuilder(resource);
            logging.AddConsoleExporter();
        });

// Hosted gateway wiring
builder.Services.AddHostedService<GatewayWiringHostedService>();

var app = builder.Build();

// Health endpoints
app.MapHealthChecks("/health/live",
    new HealthCheckOptions { Predicate = _ => false, ResponseWriter = HealthJsonWriter.WriteResponse });
app.MapHealthChecks("/health/ready",
    new HealthCheckOptions
        { Predicate = r => r.Tags.Contains("ready"), ResponseWriter = HealthJsonWriter.WriteResponse });
app.MapHealthChecks("/health", new HealthCheckOptions { ResponseWriter = HealthJsonWriter.WriteResponse });

app.MapGet("/", () => Results.Ok(new { status = "ok" }));

await app.RunAsync();