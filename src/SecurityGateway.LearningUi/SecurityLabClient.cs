using System.Net;
using System.Net.Http.Json;

namespace SecurityGateway.LearningUi;

public sealed class LearningLabOptions
{
    public const string SectionName = "LearningLab";
    public string ApiBaseUrl { get; init; } = "http://localhost:5307";
    public string DemoApiKey { get; init; } = string.Empty;
}

public sealed record LabResult(string Scenario, int StatusCode, string Status, string Payload, DateTimeOffset OccurredAt);

public sealed class SecurityLabClient(HttpClient client, LearningLabOptions options)
{
    public async Task<LabResult> RunValidOperationAsync(CancellationToken cancellationToken) =>
        await SendProtectedAsync("Valid credentials", "operator", "/api/operations/status", options.DemoApiKey, cancellationToken);

    public async Task<LabResult> RunInsufficientScopeAsync(CancellationToken cancellationToken) =>
        await SendProtectedAsync("Insufficient scope", "operator", "/api/administration/audit", options.DemoApiKey, cancellationToken);

    public async Task<LabResult> RunInvalidApiKeyAsync(CancellationToken cancellationToken) =>
        await SendProtectedAsync("Invalid API key", "operator", "/api/operations/status", "not-a-real-key", cancellationToken);

    public async Task<IReadOnlyList<LabResult>> RunQuotaAsync(CancellationToken cancellationToken)
    {
        var results = new List<LabResult>();
        for (var attempt = 1; attempt <= 4; attempt++)
            results.Add(await SendProtectedAsync($"Quota attempt {attempt}", "operator", "/api/operations/status", options.DemoApiKey, cancellationToken));
        return results;
    }

    private async Task<LabResult> SendProtectedAsync(string scenario, string profile, string path, string apiKey, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(options.DemoApiKey))
            return new LabResult(scenario, 0, "Configuration error", "LearningLab:DemoApiKey is not configured in User Secrets.", DateTimeOffset.UtcNow);

        using var tokenResponse = await client.PostAsJsonAsync("/api/tokens", new { profile }, cancellationToken);
        if (!tokenResponse.IsSuccessStatusCode)
            return await ToResult(scenario, tokenResponse, cancellationToken);
        var token = await tokenResponse.Content.ReadFromJsonAsync<TokenEnvelope>(cancellationToken: cancellationToken) ?? throw new InvalidOperationException("Token response was empty.");
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Authorization = new("Bearer", token.AccessToken);
        request.Headers.Add("X-Api-Key", apiKey);
        using var response = await client.SendAsync(request, cancellationToken);
        return await ToResult(scenario, response, cancellationToken);
    }

    private static async Task<LabResult> ToResult(string scenario, HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var payload = await response.Content.ReadAsStringAsync(cancellationToken);
        return new LabResult(scenario, (int)response.StatusCode, response.ReasonPhrase ?? ((int)response.StatusCode).ToString(), payload, DateTimeOffset.UtcNow);
    }

    private sealed record TokenEnvelope(string AccessToken);
}
