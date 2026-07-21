using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Aiva.Hub.IntegrationTests;

public sealed class HealthTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient client;
    public HealthTests(WebApplicationFactory<Program> factory) => client = factory.CreateClient();
    [Fact] public async Task Health_is_available() => Assert.True((await client.GetAsync("/health")).IsSuccessStatusCode);
}
