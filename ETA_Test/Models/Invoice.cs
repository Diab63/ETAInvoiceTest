namespace ETA_Test.Models
{
    public class Invoice
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string InvoiceNumber { get; set; } = "INV-Default";
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;
        public string SellerName { get; set; } = "DefaultSeller";
        public string BuyerName { get; set; } = "DefaultBuyer";
        public string BuyerType { get; set; } = "P"; // "B", "P", or "F"
        public string? BuyerId { get; set; } // National ID or Tax Registration
        public decimal TotalAmount { get; set; } = 350;
        public string Status { get; set; } = "Draft";
        public string? SellerTaxId { get; set; } = "379004372";
        public string? EtaSubmissionId { get; set; }

        // Add line items support
        public List<InvoiceLineItem>? LineItems { get; set; }
    }

    public class InvoiceLineItem
    {
        public string Description { get; set; } = "";
        public decimal Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; } = 0;
        public string? ItemType { get; set; }
        public string? ItemCode { get; set; }
        public string? UnitType { get; set; }
    }
}