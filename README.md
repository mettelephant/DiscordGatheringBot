# DiscordGather — Full Setup Guide (Health, Aspire, .NET 9)

This project is a Discord bot built on **NetCord**, **ASP.NET Core (.NET 9)**, **EF Core (PostgreSQL + NodaTime)**, with **OpenTelemetry** for traces/metrics/logs, **Kestrel health endpoints**, and **Aspire** for local orchestration + integration testing. Bin/obj go into a top-level `.artifacts/` folder.

---

## 1) Discord Application & Bot Setup

1. Go to the **Discord Developer Portal** → *Applications* → **New Application**.
2. Under **Bot**:
   - Click **Add Bot**.
   - Copy the **Bot Token** (use `dotnet user-secrets` for dev; secrets manager in prod).
   - **Privileged Gateway Intents**: enable **SERVER MEMBERS INTENT** *only if needed*, but **Guilds** and **Guild Message Reactions** intents must be enabled for this bot.
3. Under **OAuth2 → URL Generator**:
   - **Scopes**: `bot` and `applications.commands`.
   - **Bot Permissions**: at minimum allow **Read Messages/View Channels**, **Send Messages**, **Add Reactions**, **Use Slash Commands**.
   - Invite the bot to your server using the generated URL.

> **Slash command registration:** global commands can take several minutes to appear. For faster iteration, register per-guild.

---

## 2) Configuration (Dev & Prod)

### Dev (User Secrets)
```bash
cd src/DiscordGather
dotnet user-secrets init
dotnet user-secrets set "Bot:Token" "<YOUR_DISCORD_BOT_TOKEN>"
dotnet user-secrets set "Bot:ApplicationId" "<YOUR_APP_ID>"
```

### AppSettings (checked-in defaults)
`src/DiscordGather/appsettings.json` contains:
- `Service:Name`, `Service:Version` (CI should set **Version**)
- `ConnectionStrings:Default`
- `PersistentSettings` (poll reminder days, daily update hour)

### OpenTelemetry
- **Prod**: set `OTEL_EXPORTER_OTLP_ENDPOINT` (and TLS creds as needed).
- Optionally override resource attributes via `OTEL_RESOURCE_ATTRIBUTES` (e.g., `service.name=DiscordGather,service.version=1.2.3,deployment.environment=Production`).  
  The app also reads `Service:Name` and `Service:Version` from config and uses `ASPNETCORE_ENVIRONMENT` for environment.

### Per-Guild Poll Setup (required at least once per guild)
In a guild where the bot is present, run:
```
/poll guild-setup channelId:<#channelId> dayOfWeek:<Saturday> timeZoneId:<America/Chicago>
```
- `timeZoneId` is **IANA TZ** (TZDB), e.g., `America/Chicago`, `Europe/London`, `Asia/Tokyo`.

---

## 3) Database & Migrations (PostgreSQL)

Install EF tools (if you don’t have them):
```bash
dotnet tool install -g dotnet-ef
```

Create DB schema (first time):
```bash
dotnet ef migrations add InitialCreate --project src/DiscordGather
dotnet ef database update --project src/DiscordGather
```

**Aspire** will inject the connection string automatically into the service when run via the AppHost (see below).

---

## 4) Health Endpoints (Kestrel)

- **Liveness**: `GET /health/live` — process-level “is up” (no deps).  
- **Readiness**: `GET /health/ready` — checks **Postgres** connectivity and **Discord gateway** health.  
- **Overall**: `GET /health` — JSON with service metadata and sub-checks.

**Sample response:**
```json
{
  "service": { "name": "DiscordGather", "version": "1.0.0", "environment": "Development" },
  "status": "Healthy",
  "totalDurationMs": 18.2,
  "entries": {
    "db": { "status": "Healthy", "durationMs": 5.4, "description": "DB reachable", "data": {} },
    "discord": { "status": "Healthy", "durationMs": 0.1, "description": "Gateway OK", "data": {} }
  }
}
```

---

## 5) Build, Run, and Test

### Build (all projects)
```bash
dotnet restore
dotnet build -c Release
```

### Run the service directly
```bash
dotnet run --project src/DiscordGather -c Release
```

### Run with **Aspire AppHost** (Postgres + service)
```bash
dotnet run --project app/DiscordGather.AppHost -c Release
```
> Requires Docker. AppHost provisions a Postgres container and starts the service with the right connection string.

### Unit tests
```bash
dotnet test tests/DiscordGather.UnitTests -c Release
```

### Aspire integration tests
```bash
# Requires Docker. Unskip tests by removing [Skip] attribute in HealthEndpointsTests.cs
dotnet test tests/DiscordGather.AspireTests -c Release
```

---

## 6) Telemetry (Traces, Metrics, Logs)

- The app emits spans around poll lifecycle and reaction handling, and records metrics:
  - **Counters**: `polls_created_total`, `poll_votes_added_total`, `poll_votes_removed_total`, `poll_reminders_sent_total`
  - **Histograms**: `reaction_handling_ms`, `embed_edit_ms`
- Resource attributes include `service.name`, `service.version`, `deployment.environment`.
- **Prod**: prefer OTLP exporter only. **Dev**: console exporter is enabled.

Set environment variables:
```bash
export OTEL_EXPORTER_OTLP_ENDPOINT="http://localhost:4317"
export ASPNETCORE_ENVIRONMENT="Development"   # or Staging/Production
```

---

## 7) Container (SDK) & CI (Forgejo)

**Build local container image:**
```bash
dotnet publish src/DiscordGather -c Release /t:PublishContainer --os linux --arch x64
```

**Optional (size tuning):** In `src/DiscordGather/DiscordGather.csproj`, you can enable:
```xml
<PublishTrimmed>true</PublishTrimmed>
<ContainerBaseImage>mcr.microsoft.com/dotnet/aspnet:9.0-chiseled</ContainerBaseImage>
```
> **Warning:** Trimming can break reflection-heavy libraries. Test thoroughly before enabling in prod.

**Forgejo CI** (placeholder steps you’ll need to adapt):
- Set environment secrets: `BOT_TOKEN`, `REGISTRY`, `REGISTRY_USER`, `REGISTRY_PAT`, `OTEL_EXPORTER_OTLP_ENDPOINT`.
- Pipeline stages:
  1. `dotnet restore && dotnet build -c Release`
  2. `dotnet test -c Release`
  3. `dotnet publish src/DiscordGather -c Release /t:PublishContainer`
  4. Push the image to your registry.

---

## 8) Commands & Permissions

- Admin/setup:
  - `/poll guild-setup <channelId> <dayOfWeek> <timeZoneId>` — **admin-only**, responds ephemerally.
- User-facing:
  - `/gather set-countdown <title> <targetUtc> <channelId>` — creates a daily-updating countdown.
- Polls auto-generate options for **every occurrence of a configured weekday** in the month; users vote using **number emoji reactions** (1–5).

---

## 9) Troubleshooting

- **Slash commands not visible?** Ensure the app has `applications.commands` scope and correct permissions; wait a few minutes for global registration or use per-guild registration.
- **Reaction events missing?** Verify **Guild Message Reactions** intent is enabled and the bot has permission to read messages/add reactions in the channel.
- **Readiness failing on Discord?** The gateway may not have connected; confirm the bot token and that the bot is a member of the guild.

---

## 10) Project Layout

```
/src/DiscordGather               # service
/app/DiscordGather.AppHost       # Aspire AppHost (service + Postgres)
/tests/DiscordGather.UnitTests   # unit tests
/tests/DiscordGather.AspireTests # Aspire integration tests (Docker)
Directory.Build.props            # artifacts output folder + net9.0
global.json                      # SDK pin
.artifacts/                      # build outputs (bin/obj)
```

---

**Questions or updates?** Open an issue or ping your friendly neighborhood maintainer (hi 👋).