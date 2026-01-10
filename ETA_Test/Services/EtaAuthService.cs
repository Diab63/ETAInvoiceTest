using System.Net.Http.Headers;
using System.Text.Json;

public class EtaAuthService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public EtaAuthService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    /// <summary>
    /// Get ETA access token
    /// </summary>
    /// <param name="onBehalfOf">Optional: taxpayer registration number if login as intermediary</param>
    public async Task<string> GetAccessTokenAsync(string? onBehalfOf = null)
    {
        // 1️⃣ Token URL
        var tokenUrl = _config["ETA:BaseUrl"] + "/connect/token";

        // 2️⃣ Remove previous headers
        _httpClient.DefaultRequestHeaders.Clear();

        // 3️⃣ Optional intermediary login
        if (!string.IsNullOrEmpty(onBehalfOf))
        {
            _httpClient.DefaultRequestHeaders.Add("onbehalfof", onBehalfOf);
        }

        // 4️⃣ Prepare form data (client_id/client_secret in body)
        var form = new Dictionary<string, string>
        {
            { "grant_type", "client_credentials" },
            { "client_id", _config["ETA:ClientId"] },
            { "client_secret", _config["ETA:ClientSecret"] },
            { "scope", "InvoicingAPI" } 
        };

        var content = new FormUrlEncodedContent(form);

        // 5️⃣ Send POST
        var response = await _httpClient.PostAsync(tokenUrl, content);
        var responseContent = await response.Content.ReadAsStringAsync();

        // 6️⃣ Throw if error
        if (!response.IsSuccessStatusCode)
            throw new Exception($"ETA Token request failed. Status: {response.StatusCode}, Response: {responseContent}");

        // 7️⃣ Parse JSON and return access_token
        using var doc = JsonDocument.Parse(responseContent);
        var token = doc.RootElement.GetProperty("access_token").GetString()!;
        return token;
    }
}
