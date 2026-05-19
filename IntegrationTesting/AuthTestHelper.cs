using System.Net.Http.Headers;
using System.Net.Http.Json;
using Project.DTOs;

public class AuthTestHelper
{
    private readonly HttpClient _client;

    public AuthTestHelper(HttpClient client)
    {
        _client = client;
    }

    public async Task<HttpClient> GetAuthenticatedClient()
    {
        var login = new LoginDto
        {
            Username = "admin",
            Password = "123"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", login);
        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadFromJsonAsync<TokenResponse>();

        var client = _client;
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token!.Token);

        return client;
    }
}