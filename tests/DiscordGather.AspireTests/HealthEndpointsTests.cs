using System.Threading.Tasks;
using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Xunit;

namespace DiscordGather.AspireTests;

public class HealthEndpointsTests : IAsyncLifetime
{
    private DistributedApplication _app = null!;

    public async Task InitializeAsync()
    {
        // Provide parameter values through args (maps into configuration)
        var appHost = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.DiscordGather_AppHost>(
            [
                "--Parameters:pg-user=postgres",
                    "--Parameters:pg-password=postgres",
                    "--environment=Testing"
            ]);

        _app = await appHost.BuildAsync();
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task HealthEndpoints_ReturnHealthy_OnStartup()
    {
        var http = _app.CreateHttpClient("discordgather");
        var resp = await http.GetAsync("/health");
        resp.EnsureSuccessStatusCode();
    }
}