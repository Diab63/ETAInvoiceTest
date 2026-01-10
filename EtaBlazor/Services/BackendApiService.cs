using System.Net.Http.Json;
using System.Text.Json;

namespace EtaBlazor.Services
{
    public class BackendApiService
    {
        private readonly HttpClient _httpClient;

        public BackendApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<SubmitInvoiceResponse> SubmitInvoiceAsync(BackendInvoiceDto invoice)
        {
            try
            {
                Console.WriteLine($"Sending to backend: {JsonSerializer.Serialize(invoice)}");

                var response = await _httpClient.PostAsJsonAsync("api/invoices/submit", invoice);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Backend error: {response.StatusCode} - {errorContent}");
                }

                var result = await response.Content.ReadFromJsonAsync<SubmitInvoiceResponse>();
                return result ?? throw new Exception("No response from backend");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw;
            }
        }
    }

    // DTO to match backend Invoice model
    public class BackendInvoiceDto
    {
        public string InvoiceNumber { get; set; } = "";
        public DateTime IssueDate { get; set; }
        public string SellerName { get; set; } = "Your Company Name";
        public string BuyerName { get; set; } = "";
        public string BuyerType { get; set; } = "P";
        public string? BuyerId { get; set; }
        public decimal TotalAmount { get; set; }
        public List<LineItemDto>? LineItems { get; set; }
    }

    public class LineItemDto
    {
        public string Description { get; set; } = "";
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? ItemType { get; set; }
        public string? ItemCode { get; set; }
        public string? UnitType { get; set; }
    }

    public class SubmitInvoiceResponse
    {
        public Guid Id { get; set; }
        public string InvoiceNumber { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmissionId { get; set; } = "";
    }
}