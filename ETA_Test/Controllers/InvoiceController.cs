using ETA_Test.Mappers;
using ETA_Test.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/invoices")]
public class InvoiceController : ControllerBase
{
    private readonly EtaInvoiceService _invoiceService;

    public InvoiceController(EtaInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpPost("submit")]
    public async Task<IActionResult> SubmitInvoice([FromBody] Invoice invoice)
    {
        if (string.IsNullOrWhiteSpace(invoice.InvoiceNumber))
            invoice.InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}";

        if (string.IsNullOrWhiteSpace(invoice.BuyerName))
            invoice.BuyerName = "Default Buyer";

        if (invoice.TotalAmount <= 0)
            invoice.TotalAmount = 1;

        var etaSubmission = InvoiceToEtaMapper.MapToV09(invoice);


        string submissionId = await _invoiceService.SubmitInvoiceAsync(etaSubmission);

        invoice.Status = "Submitted";
        invoice.EtaSubmissionId = submissionId;

        return Ok(new
        {
            invoice.Id,
            invoice.InvoiceNumber,
            invoice.Status,
            submissionId
        });
    }

}
