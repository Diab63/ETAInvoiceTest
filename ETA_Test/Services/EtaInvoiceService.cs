using ETA_Test.Models.Eta; // ✅ important!
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public class EtaInvoiceService
{
    private readonly HttpClient _httpClient;
    private readonly EtaAuthService _authService;
    private readonly IConfiguration _config;

    public EtaInvoiceService(HttpClient httpClient, EtaAuthService authService, IConfiguration config)
    {
        _httpClient = httpClient;
        _authService = authService;
        _config = config;
    }

    public async Task<string> SubmitInvoiceAsync(EtaInvoiceSubmission submission)
    {
        var token = await _authService.GetAccessTokenAsync();

        var url = _config["ETA:BaseUrl2"] + "/api/v1.0/documentsubmissions/";

        // Serialize submission JSON
        var json = JsonSerializer.Serialize(submission, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        });

        // Prepare HttpRequestMessage
        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        // Add Bearer token
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Send request
        var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"ETA submission failed. Status: {response.StatusCode}, Response: {errorBody}");
        }

        return await response.Content.ReadAsStringAsync();
    }
}
