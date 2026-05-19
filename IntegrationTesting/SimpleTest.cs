using System.Net;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;

public class CompanyTests : IClassFixture<TestingDB>
{
    private readonly WebApplicationFactory<Program> _factory;

    public CompanyTests(TestingDB factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Debug_GetCompanies()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/company");

        var text = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.Unauthorized
        );
    }
}