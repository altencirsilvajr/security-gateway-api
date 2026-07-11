using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace SecurityGateway.Tests;

public sealed class SecurityFlowTests
{
    [Fact]
    public async Task Valid_jwt_and_api_key_allow_operational_request()
    {
        using var factory = new SecurityGatewayFactory();
        using var client = factory.CreateClient();
        var response = await SendProtectedAsync(client, "operator", "/api/operations/status", "integration-api-key");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Operator_without_administration_scope_receives_403_problem_details()
    {
        using var factory = new SecurityGatewayFactory();
        using var client = factory.CreateClient();
        var response = await SendProtectedAsync(client, "operator", "/api/administration/audit", "integration-api-key");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Contains("forbidden", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Invalid_api_key_receives_401_problem_details()
    {
        using var factory = new SecurityGatewayFactory();
        using var client = factory.CreateClient();
        var response = await SendProtectedAsync(client, "operator", "/api/operations/status", "wrong-key");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("unauthorized", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Fourth_client_request_in_window_receives_429_problem_details()
    {
        using var factory = new SecurityGatewayFactory();
        using var client = factory.CreateClient();
        for (var attempt = 1; attempt <= 3; attempt++)
            Assert.Equal(HttpStatusCode.OK, (await SendProtectedAsync(client, "administrator", "/api/administration/audit", "integration-api-key")).StatusCode);
        var response = await SendProtectedAsync(client, "administrator", "/api/administration/audit", "integration-api-key");
        Assert.Equal((HttpStatusCode)429, response.StatusCode);
        Assert.Contains("quota-exceeded", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<HttpResponseMessage> SendProtectedAsync(HttpClient client, string profile, string path, string key)
    {
        var tokenResponse = await client.PostAsJsonAsync("/api/tokens", new { profile });
        if (!tokenResponse.IsSuccessStatusCode)
            throw new Xunit.Sdk.XunitException($"Token endpoint returned {(int)tokenResponse.StatusCode}: {await tokenResponse.Content.ReadAsStringAsync()}");
        var token = await tokenResponse.Content.ReadFromJsonAsync<TokenResponse>();
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);
        request.Headers.Add("X-Api-Key", key);
        return await client.SendAsync(request);
    }

    private sealed record TokenResponse(string AccessToken);
}
