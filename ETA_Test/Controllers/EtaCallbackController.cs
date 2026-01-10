using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/eta/notifications")]
public class EtaCallbackController : ControllerBase
{
    // Invoice notifications
    [HttpPost("invoice")]
    public async Task<IActionResult> InvoiceCallback()
    {
        using var reader = new StreamReader(Request.Body);
        var json = await reader.ReadToEndAsync();
        Console.WriteLine("Invoice callback received:");
        Console.WriteLine(json);
        return Ok();
    }

}
