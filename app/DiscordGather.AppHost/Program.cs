using Projects;

var builder = DistributedApplication.CreateBuilder(args);

// 1) Parameters (so tests/CI can override easily)
var pgUser = builder.AddParameter("pg-user", false);
var pgPass = builder.AddParameter("pg-password", true);

// 2) Postgres server + data volume
var pg = builder.AddPostgres("pg", pgUser, pgPass)
    .WithDataVolume();

// 3) Concrete database resource (this is what gives you GetConnectionString)
var db = pg.AddDatabase("discordgather");

// 4) Your service under test
var svc = builder.AddProject<DiscordGather>("discordgather")
    // This reference wires up connection string + health deps automatically.
    .WithReference(db, "Default")
    .WithHttpHealthCheck("/health");

// Optional: if your bot token should be blank in tests
svc.WithEnvironment("Bot__Token", "TEST_TOKEN");

// Build & run the distributed app
builder.Build().Run();