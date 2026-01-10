namespace EtaBlazor.Models.Eta
{
    public class InvoiceLine
    {
        public string description { get; set; }
        public decimal quantity { get; set; }
        public UnitValue unitValue { get; set; } = new();
    }
}
