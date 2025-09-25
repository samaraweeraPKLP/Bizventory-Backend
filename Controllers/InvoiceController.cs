using Microsoft.AspNetCore.Mvc;
using SIMS.Data;
using SIMS.Models;

namespace SIMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvoiceController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("create")]
        public IActionResult CreateInvoice([FromBody] Invoice invoice)
        {
            if (invoice == null || invoice.Items == null || invoice.Items.Count == 0)
                return BadRequest("Invoice data or items missing");

            // Add invoice
            _context.Invoices.Add(invoice);
            _context.SaveChanges();

            return Ok(new { message = "Invoice saved successfully", invoiceId = invoice.Id });
        }
    }
}
