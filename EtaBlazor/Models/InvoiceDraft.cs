using EtaBlazor.Models.Eta;

namespace EtaBlazor.Models
{
    public class InvoiceDraft
    {
        // Step 1
        public string DocumentType { get; set; } = "I";
        public string DocumentVersion { get; set; } = "0.9";

        // Step 2 - Auto-generated Internal ID
        public string InternalId { get; set; } = GenerateInternalId();
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;
        public DateTime? DeliveryDate { get; set; }

        // Step 3 - Issuer (Your company)
        public Party Issuer { get; set; } = new();
        public string IssuerTaxId { get; set; } = "379004372"; // Default tax ID

        // Step 3 - Receiver (Customer)
        public Party Receiver { get; set; } = new();
        public string ReceiverType { get; set; } = "P";

        // Step 4 - Items
        public List<InvoiceLine> Lines { get; set; } = new();

        // Tax Rate
        public decimal TaxRate { get; set; } = 14m; // 14% VAT

        // Helper method to generate unique ID
        private static string GenerateInternalId()
        {
            return $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper()}";
        }

        // Method to regenerate ID if needed
        public void RegenerateInternalId()
        {
            InternalId = GenerateInternalId();
        }
    }
}