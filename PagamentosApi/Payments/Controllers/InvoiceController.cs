using Microsoft.AspNetCore.Mvc;
using PagamentosApi.Services;

[ApiController]
[Route("api/[controller]")]
public class InvoiceController : ControllerBase
{
    private readonly InvoiceService _invoiceService;

    public InvoiceController(InvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpPost("{paymentId}/emit")]
    public async Task<ActionResult> EmitInvoice(int paymentId)
    {
        var invoice = await _invoiceService.EmitAsync(paymentId);
        return Ok(invoice);
    }
}
