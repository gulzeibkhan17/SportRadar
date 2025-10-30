
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace SportRadar.UnitTests.UnitTests
{
    public class ProgramStartupTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        public ProgramStartupTests(WebApplicationFactory<Program> factory) => _factory = factory;

        [Fact]
        public async Task Swagger_ShouldLoad()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/swagger/index.html");
            Assert.True(response.StatusCode is System.Net.HttpStatusCode.OK
                        or System.Net.HttpStatusCode.Redirect);
        }
    }
}
