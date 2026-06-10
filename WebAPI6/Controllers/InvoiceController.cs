

using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI6.Models;

namespace WebAPI6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly WebAPI6Context _context;

        public InvoiceController(WebAPI6Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Invoice>>> GetInvoices()
        {
            return await _context.Invoice.Include(i => i.User).Include(i => i.Company).Include(i => i.Client).ToListAsync();
        }

        [HttpGet("Company/{companyId}")]
        public async Task<ActionResult<IEnumerable<Invoice>>> GetInvoicesByCompany(int companyId)
        {
            var invoice = await _context.Invoice
                                         .Where(i => i.CompanyID == companyId)
                                         .Include(i => i.Client)  // Include Client data in the response
                                         .ToListAsync();

            if (invoice == null)
            {
                return NotFound();
            }

            return invoice;
        }

        [HttpGet("All")]
        public async Task<ActionResult<Invoice>> GetInvoice(string id)
        {
            var invoice = await _context.Invoice.Include(i => i.User)
                                                .Include(i => i.Company)
                                                .Include(i => i.Client)  // Include Client data
                                                .FirstOrDefaultAsync(i => i.InvoiceNumber == id);

            if (invoice == null)
            {
                return NotFound();
            }

            return invoice;
        }

        [HttpGet("{invoiceNumber}")]
        public async Task<ActionResult<InvoiceDto>> GetInvoiceByNumber(string invoiceNumber)
        {
            var invoice = await _context.Invoice
                .Include(i => i.Items)
                .Include(i => i.Company)
                .Include(i => i.Client)  // Include Client data
                .FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber);

            if (invoice == null)
            {
                return NotFound();
            }

            var invoiceDto = new InvoiceDto
            {
                InvoiceNumber = invoice.InvoiceNumber,
                UserID = invoice.UserID,
                CompanyID = invoice.CompanyID,
                Total = invoice.Total,
                Date = invoice.Date,
                ClientName = invoice.Client.clientName,  // Use Client's name
                MobileNumber = invoice.Client.PhoneNumber,  // Use Client's phone number
                Tax = invoice.Tax,
                Discount = invoice.Discount,
                CompanyName = invoice.Company.CompanyName,
                CompanyAddress = invoice.Company.CompanyAddress,
                PaidAmount = invoice.PaidAmount,
                AdvanceAmount = invoice.AdvanceAmount,
                RemainingBalance = invoice.RemainingBalance,
                Items = invoice.Items.Select(item => new InvoiceItemData
                {
                    InvoiceNumber = item.InvoiceNumber,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                }).ToList()
            };

            return invoiceDto;
        }




        /*[HttpPost]
        public async Task<IActionResult> PostInvoice([FromBody] InvoiceData invoiceData)


        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }



            var existingClient = await _context.Client
                .FirstOrDefaultAsync(c => c.PhoneNumber == invoiceData.MobileNumber);

            if (existingClient == null)
            {
                existingClient = new Client
                {
                    clientName = invoiceData.ClientName,
                    PhoneNumber = invoiceData.MobileNumber,
                };

                _context.Client.Add(existingClient);
                await _context.SaveChangesAsync();
            }



            // Use the base of the invoice number and handle suffix
            string baseInvoiceNumber = invoiceData.InvoiceNumber;
            string newInvoiceNumber = baseInvoiceNumber;
            int suffix = 1;

            // Check if an invoice with the base number exists and append a suffix if needed
            while (await _context.Invoice.AnyAsync(i => i.InvoiceNumber == newInvoiceNumber))
            {
                newInvoiceNumber = $"{baseInvoiceNumber}-{suffix}";
                suffix++;
            }

            // Find or create a BaseInvoiceNumberId
            var existingBaseInvoice = await _context.Invoice
                .FirstOrDefaultAsync(i => i.BaseInvoiceNumber == baseInvoiceNumber);

            int baseInvoiceNumberId;
            if (existingBaseInvoice != null)
            {
                baseInvoiceNumberId = existingBaseInvoice.BaseInvoiceNumberId;
            }
            else
            {
                // Find the maximum existing BaseInvoiceNumberId and increment it
                int maxBaseInvoiceNumberId = await _context.Invoice
                    .MaxAsync(i => (int?)i.BaseInvoiceNumberId) ?? 0;

                baseInvoiceNumberId = maxBaseInvoiceNumberId + 1;
            }

            var invoice = new Invoice
            {
                InvoiceNumber = newInvoiceNumber, // Use the unique invoice number
                BaseInvoiceNumber = baseInvoiceNumber, // Store the base invoice number for grouping
                BaseInvoiceNumberId = baseInvoiceNumberId, // Assign the common ID for the base number
                UserID = invoiceData.UserID,
                CompanyID = invoiceData.CompanyID,
                Total = invoiceData.Total, // Original total
                Date = invoiceData.Date,
                ClientId = existingClient.clientId,
                Tax = invoiceData.Tax,
                Discount = invoiceData.Discount,
                PaidAmount = invoiceData.PaidAmount,  // Add the paid amount in the invoice
                AdvanceAmount = invoiceData.AdvanceAmount,  // Add the advance amount
                                                            // Calculate the remaining balance considering the advance and paid amount
                RemainingBalance = invoiceData.Total - invoiceData.AdvanceAmount - invoiceData.PaidAmount,
                PendingStatus = "Pending"
            };

            _context.Invoice.Add(invoice);
            await _context.SaveChangesAsync();

            foreach (var item in invoiceData.Items)
            {
                var invoiceItem = new InvoiceItem
                {
                    InvoiceNumber = invoice.InvoiceNumber,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                };

                _context.InvoiceItem.Add(invoiceItem);
            }

            await _context.SaveChangesAsync();

            await UpdatePendingInvoices(invoice.BaseInvoiceNumberId);


            return Ok(invoice);
        }

        [HttpPost]
        public async Task<IActionResult> PostInvoice([FromBody] InvoiceData invoiceData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingClient = await _context.Client
                .FirstOrDefaultAsync(c => c.PhoneNumber == invoiceData.MobileNumber);

            if (existingClient == null)
            {
                existingClient = new Client
                {
                    clientName = invoiceData.ClientName,
                    PhoneNumber = invoiceData.MobileNumber,
                };

                _context.Client.Add(existingClient);
                await _context.SaveChangesAsync();
            }


            // Extract the base invoice number by removing any suffix after the last '-'
            string baseInvoiceNumber = invoiceData.InvoiceNumber;
            if (baseInvoiceNumber.Contains("-"))
            {
                baseInvoiceNumber = baseInvoiceNumber.Substring(0, baseInvoiceNumber.LastIndexOf("-"));
            }

            string newInvoiceNumber = baseInvoiceNumber;
            int suffix = 1;

            // Ensure the invoice number is unique by appending a suffix
            while (await _context.Invoice.AnyAsync(i => i.InvoiceNumber == newInvoiceNumber))
            {
                newInvoiceNumber = $"{baseInvoiceNumber}-{suffix}";
                suffix++;
            }


            // Find or create a BaseInvoiceNumberId
            var existingBaseInvoice = await _context.Invoice
                .FirstOrDefaultAsync(i => i.BaseInvoiceNumber == baseInvoiceNumber);

            int baseInvoiceNumberId;
            if (existingBaseInvoice != null)
            {
                baseInvoiceNumberId = existingBaseInvoice.BaseInvoiceNumberId;
            }
            else
            {
                int maxBaseInvoiceNumberId = await _context.Invoice
                    .MaxAsync(i => (int?)i.BaseInvoiceNumberId) ?? 0;

                baseInvoiceNumberId = maxBaseInvoiceNumberId + 1;
            }

            var invoice = new Invoice
            {
                InvoiceNumber = newInvoiceNumber, // Unique invoice number
                BaseInvoiceNumber = baseInvoiceNumber, // Clean base invoice number for grouping
                BaseInvoiceNumberId = baseInvoiceNumberId, // Assign common ID for the base number
                UserID = invoiceData.UserID,
                CompanyID = invoiceData.CompanyID,
                Total = invoiceData.Total,
                Date = invoiceData.Date,
                ClientId = existingClient.clientId,
                Tax = invoiceData.Tax,
                Discount = invoiceData.Discount,
                PaidAmount = invoiceData.PaidAmount,
                AdvanceAmount = invoiceData.AdvanceAmount,
                RemainingBalance = invoiceData.Total - invoiceData.AdvanceAmount - invoiceData.PaidAmount,
                PendingStatus = "Pending"
            };

            _context.Invoice.Add(invoice);
            await _context.SaveChangesAsync();



            foreach (var item in invoiceData.Items)
            {
                var invoiceItem = new InvoiceItem
                {
                    InvoiceNumber = invoice.InvoiceNumber,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                };

                _context.InvoiceItem.Add(invoiceItem);
            }

            await _context.SaveChangesAsync();
            await UpdatePendingInvoices(invoice.BaseInvoiceNumberId);

            return Ok(invoice);
        }

        [HttpGet("Group/{baseInvoiceNumber}")]
        public async Task<ActionResult<IEnumerable<Invoice>>> GetInvoicesByGroup(string baseInvoiceNumber)
        {
            var invoices = await _context.Invoice
                .Where(i => i.BaseInvoiceNumber == baseInvoiceNumber)
                .ToListAsync();

            if (!invoices.Any())
            {
                return NotFound();
            }

            return Ok(invoices);
        }



        private async Task UpdatePendingInvoices(int baseInvoiceNumberId)
        {
            // Get all invoices for the same BaseInvoiceNumberId where PendingStatus is "Pending"
            var pendingInvoices = await _context.Invoice
                .Where(i => i.BaseInvoiceNumberId == baseInvoiceNumberId && i.PendingStatus == "Pending")
                .ToListAsync();

            // Check if any invoice in the group has a RemainingBalance <= 0
            bool anyInvoicePaid = pendingInvoices.Any(i => i.RemainingBalance <= 0);

            // If any invoice has RemainingBalance <= 0, mark all invoices in this group as Complete
            if (anyInvoicePaid)
            {
                foreach (var invoice in pendingInvoices)
                {
                    invoice.PendingStatus = "Complete";  // Mark invoice as complete
                }
            }

            // Save the changes to the database
            await _context.SaveChangesAsync();
        }





        private async Task UpdatePendingInvoices(int baseInvoiceNumberId)
        {
            var invoices = await _context.Invoice
                .Where(i => i.BaseInvoiceNumberId == baseInvoiceNumberId)
                .OrderBy(i => i.Date)
                .ToListAsync();

            decimal remaining = 0;

            foreach (var invoice in invoices)
            {
                // Update remaining balance using the last invoice's remaining balance minus paid amount
                invoice.RemainingBalance = remaining - invoice.PaidAmount;

                // Ensure the remaining balance doesn't go negative
                remaining = invoice.RemainingBalance;

                // Update the pending status
                invoice.PendingStatus = invoice.RemainingBalance <= 0 ? "Complete" : "Pending";
            }

            await _context.SaveChangesAsync();
        }
*/



    /*    [HttpPost]
        public async Task<IActionResult> PostInvoice([FromBody] InvoiceData invoiceData)


        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }



            var existingClient = await _context.Client
                .FirstOrDefaultAsync(c => c.PhoneNumber == invoiceData.MobileNumber);

            if (existingClient == null)
            {
                existingClient = new Client
                {
                    clientName = invoiceData.ClientName,
                    PhoneNumber = invoiceData.MobileNumber,
                };

                _context.Client.Add(existingClient);
                await _context.SaveChangesAsync();
            }



            // Use the base of the invoice number and handle suffix
            string baseInvoiceNumber = invoiceData.InvoiceNumber;
            string newInvoiceNumber = baseInvoiceNumber;
            int suffix = 1;

            // Check if an invoice with the base number exists and append a suffix if needed
            while (await _context.Invoice.AnyAsync(i => i.InvoiceNumber == newInvoiceNumber))
            {
                newInvoiceNumber = $"{baseInvoiceNumber}-{suffix}";
                suffix++;
            }

            // Find or create a BaseInvoiceNumberId
            var existingBaseInvoice = await _context.Invoice
                .FirstOrDefaultAsync(i => i.BaseInvoiceNumber == baseInvoiceNumber);

            int baseInvoiceNumberId;
            if (existingBaseInvoice != null)
            {
                baseInvoiceNumberId = existingBaseInvoice.BaseInvoiceNumberId;
            }
            else
            {
                // Find the maximum existing BaseInvoiceNumberId and increment it
                int maxBaseInvoiceNumberId = await _context.Invoice
                    .MaxAsync(i => (int?)i.BaseInvoiceNumberId) ?? 0;

                baseInvoiceNumberId = maxBaseInvoiceNumberId + 1;
            }

            var invoice = new Invoice
            {
                InvoiceNumber = newInvoiceNumber, // Use the unique invoice number
                BaseInvoiceNumber = baseInvoiceNumber, // Store the base invoice number for grouping
                BaseInvoiceNumberId = baseInvoiceNumberId, // Assign the common ID for the base number
                UserID = invoiceData.UserID,
                CompanyID = invoiceData.CompanyID,
                Total = invoiceData.Total, // Original total
                Date = invoiceData.Date,
                ClientId = existingClient.clientId,
                Tax = invoiceData.Tax,
                Discount = invoiceData.Discount,
                PaidAmount = invoiceData.PaidAmount,  // Add the paid amount in the invoice
                AdvanceAmount = invoiceData.AdvanceAmount,  // Add the advance amount
                                                            // Calculate the remaining balance considering the advance and paid amount
                RemainingBalance = invoiceData.Total - invoiceData.AdvanceAmount - invoiceData.PaidAmount,
                PendingStatus = "Pending"
            };

            _context.Invoice.Add(invoice);
            await _context.SaveChangesAsync();

            foreach (var item in invoiceData.Items)
            {
                var invoiceItem = new InvoiceItem
                {
                    InvoiceNumber = invoice.InvoiceNumber,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                };

                _context.InvoiceItem.Add(invoiceItem);
            }

            await _context.SaveChangesAsync();

            await UpdatePendingInvoices(invoice.BaseInvoiceNumberId);


            return Ok(invoice);
        }*/

        [HttpPost]
        public async Task<IActionResult> PostInvoice([FromBody] InvoiceData invoiceData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            /*  var existingClient = await _context.Client
                  .FirstOrDefaultAsync(c => c.PhoneNumber == invoiceData.MobileNumber);

              if (existingClient == null)
              {
                  existingClient = new Client
                  {
                      clientName = invoiceData.ClientName,
                      PhoneNumber = invoiceData.MobileNumber,
                  };

                  _context.Client.Add(existingClient);
                  await _context.SaveChangesAsync();
              }*/

            var existingClient = await _context.Client
               .FirstOrDefaultAsync(c => c.PhoneNumber == invoiceData.MobileNumber);

            if (existingClient == null)
            {
                existingClient = new Client
                {
                    clientName = invoiceData.ClientName,
                    PhoneNumber = invoiceData.MobileNumber,
                };

                _context.Client.Add(existingClient);
                await _context.SaveChangesAsync();
            }


            // Extract the base invoice number by removing any suffix after the last '-'
            string baseInvoiceNumber = invoiceData.InvoiceNumber;
            if (baseInvoiceNumber.Contains("-"))
            {
                baseInvoiceNumber = baseInvoiceNumber.Substring(0, baseInvoiceNumber.LastIndexOf("-"));
            }

            string newInvoiceNumber = baseInvoiceNumber;
            int suffix = 1;

            // Ensure the invoice number is unique by appending a suffix
            while (await _context.Invoice.AnyAsync(i => i.InvoiceNumber == newInvoiceNumber))
            {
                newInvoiceNumber = $"{baseInvoiceNumber}-{suffix}";
                suffix++;
            }


            // Find or create a BaseInvoiceNumberId
            var existingBaseInvoice = await _context.Invoice
                .FirstOrDefaultAsync(i => i.BaseInvoiceNumber == baseInvoiceNumber);

            int baseInvoiceNumberId;
            if (existingBaseInvoice != null)
            {
                baseInvoiceNumberId = existingBaseInvoice.BaseInvoiceNumberId;
            }
            else
            {
                int maxBaseInvoiceNumberId = await _context.Invoice
                    .MaxAsync(i => (int?)i.BaseInvoiceNumberId) ?? 0;

                baseInvoiceNumberId = maxBaseInvoiceNumberId + 1;
            }

            // Get the latest invoice for the same BaseInvoiceNumberId
            var lastInvoice = await _context.Invoice
                .Where(i => i.BaseInvoiceNumberId == baseInvoiceNumberId)
                .OrderByDescending(i => i.Date)
                .FirstOrDefaultAsync();

            decimal remainingBalance;

            if (lastInvoice == null)
            {
                // First invoice: Total - Advance - Paid
                remainingBalance = invoiceData.Total - invoiceData.AdvanceAmount - invoiceData.PaidAmount;
            }
            else
            {
                // Subsequent payments: Previous Remaining Balance - New Paid Amount
                remainingBalance = lastInvoice.RemainingBalance - invoiceData.PaidAmount;
            }

            // Ensure the remaining balance is not negative
            remainingBalance = Math.Max(remainingBalance, 0);

            var invoice = new Invoice
            {
                InvoiceNumber = newInvoiceNumber,
                BaseInvoiceNumber = baseInvoiceNumber,
                BaseInvoiceNumberId = baseInvoiceNumberId,
                UserID = invoiceData.UserID,
                CompanyID = invoiceData.CompanyID,
                Total = invoiceData.Total,
                Date = invoiceData.Date,
                ClientId = existingClient.clientId,
                Tax = invoiceData.Tax,
                Discount = invoiceData.Discount,
                PaidAmount = invoiceData.PaidAmount,
                AdvanceAmount = invoiceData.AdvanceAmount,
                RemainingBalance = remainingBalance,
                PendingStatus = remainingBalance <= 0 ? "Complete" : "Pending"
            };


            _context.Invoice.Add(invoice);
            await _context.SaveChangesAsync();



            foreach (var item in invoiceData.Items)
            {
                var invoiceItem = new InvoiceItem
                {
                    InvoiceNumber = invoice.InvoiceNumber,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                };

                _context.InvoiceItem.Add(invoiceItem);
            }

            await _context.SaveChangesAsync();
            await UpdatePendingInvoices(invoice.BaseInvoiceNumberId);

            return Ok(invoice);
        }

        [HttpGet("Group/{baseInvoiceNumber}")]
        public async Task<ActionResult<IEnumerable<Invoice>>> GetInvoicesByGroup(string baseInvoiceNumber)
        {
            var invoices = await _context.Invoice
                .Where(i => i.BaseInvoiceNumber == baseInvoiceNumber)
                .ToListAsync();

            if (!invoices.Any())
            {
                return NotFound();
            }

            return Ok(invoices);
        }



        private async Task UpdatePendingInvoices(int baseInvoiceNumberId)
        {
            // Get all invoices for the same BaseInvoiceNumberId
            var invoices = await _context.Invoice
                .Where(i => i.BaseInvoiceNumberId == baseInvoiceNumberId)
                .ToListAsync();

            if (!invoices.Any())
                return;

            // Check if any invoice in the group has RemainingBalance <= 0
            bool anyInvoiceZeroBalance = invoices.Any(i => i.RemainingBalance <= 0);

            // If any invoice has zero balance, mark all as "Complete"
            foreach (var invoice in invoices)
            {
                invoice.PendingStatus = anyInvoiceZeroBalance ? "Complete" : "Pending";
            }

            // Save the changes to the database
            await _context.SaveChangesAsync();
        }









        [HttpPut("{id}")]
        public async Task<IActionResult> PutInvoice(string id, Invoice invoice)
        {
            if (id != invoice.InvoiceNumber)
            {
                return BadRequest();
            }

            _context.Entry(invoice).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InvoiceExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpGet("Client/{clientId}")]
        public async Task<ActionResult<IEnumerable<Invoice>>> GetInvoicesByClientId(int clientId)
        {
            var invoices = await _context.Invoice
                .Where(i => i.ClientId == clientId)
                .Include(i => i.Items)
                .Include(i => i.Company)
                .Include(i => i.Client)  // Include Client data
                .ToListAsync();

            if (!invoices.Any())
            {
                return NotFound(new { message = "No invoices found for this client." });
            }

            return Ok(invoices);
        }

        [HttpGet("Unsettled")]
        public async Task<ActionResult<IEnumerable<InvoiceDto>>> GetUnsettledInvoices(string clientName, string mobileNumber)
        {
            var unsettledInvoices = await _context.Invoice
                .Include(i => i.Client) // Ensure Client is included
                .Include(i => i.Items)
                .Where(i => i.Client.clientName == clientName && i.Client.PhoneNumber == mobileNumber && i.Total > i.PaidAmount)
                .ToListAsync();

            if (!unsettledInvoices.Any())
            {
                return NotFound();
            }

            var invoiceDtos = unsettledInvoices.Select(invoice => new InvoiceDto
            {
                InvoiceNumber = invoice.InvoiceNumber,
                ClientName = invoice.Client.clientName,
                MobileNumber = invoice.Client.PhoneNumber,
                Total = invoice.Total,
                PaidAmount = invoice.PaidAmount,
                RemainingBalance = invoice.RemainingBalance,
                AdvanceAmount = invoice.AdvanceAmount,
                Items = invoice.Items.Select(item => new InvoiceItemData
                {
                    InvoiceNumber = item.InvoiceNumber,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                }).ToList()
            }).ToList();

            return invoiceDtos;
        }


        [HttpGet("check-mobile/{mobileNumber}")]
        public async Task<ActionResult<object>> CheckMobileNumber(string mobileNumber, [FromQuery] string clientName)
        {
            // Check for clients with the same mobile number
            var matchingClient = await _context.Client
                .Where(c => c.PhoneNumber == mobileNumber)
                .ToListAsync();

            if (!matchingClient.Any())
            {
                return Ok(new { exists = false, isUnsettled = false });
            }

            // Check if any of the clients with the same mobile number have a different name
            var validClient = matchingClient.FirstOrDefault(c => c.clientName.Equals(clientName, StringComparison.OrdinalIgnoreCase));

            if (validClient == null)
            {
                return BadRequest(new { message = "This mobile number is already registered under a different name. Please verify the name and try again." });
            }

            // If the client name matches, check for unsettled invoices (if needed)
            // Add your logic to check for unsettled invoices here if required

            return Ok(new { exists = true });
        }

        [HttpGet("check-mobile-exists/{mobileNumber}")]
        public async Task<ActionResult<object>> CheckMobileNumberExists(string mobileNumber)
        {
            // Check if the mobile number exists in the Client table
            var existingClient = await _context.Client
                .FirstOrDefaultAsync(c => c.PhoneNumber == mobileNumber);

            if (existingClient == null)
            {
                // If the mobile number doesn't exist in the database, return a response indicating it doesn't exist
                return Ok(new { exists = false });
            }

            // If the mobile number exists, return the response indicating that the number is already registered
            return Ok(new { exists = true, clientName = existingClient.clientName });
        }

        [HttpGet("PendingByCustomer")]
        public async Task<ActionResult<IEnumerable<InvoiceDto>>> GetPendingInvoicesByCustomer(string clientName, string mobileNumber)
        {
            var pendingInvoices = await _context.Invoice
                .Include(i => i.Client)
                .Include(i => i.Company)
                .Include(i => i.Items)
                .Where(i => i.Client.clientName == clientName && i.Client.PhoneNumber == mobileNumber && i.PendingStatus == "Pending")
                .ToListAsync();

            if (!pendingInvoices.Any())
            {
                return NotFound(new { message = "No pending invoices found for this customer." });
            }

            var invoiceDtos = pendingInvoices.Select(invoice => new InvoiceDto
            {
                InvoiceNumber = invoice.InvoiceNumber,
                BaseInvoiceNumber=invoice.BaseInvoiceNumber,    
                UserID = invoice.UserID,
                CompanyID = invoice.CompanyID,
                Total = invoice.Total,
                Date = invoice.Date,
                ClientName = invoice.Client.clientName,
                MobileNumber = invoice.Client.PhoneNumber,
                Tax = invoice.Tax,
                Discount = invoice.Discount,
                CompanyName = invoice.Company.CompanyName,
                CompanyAddress = invoice.Company.CompanyAddress,
                PaidAmount = invoice.PaidAmount,
                AdvanceAmount = invoice.AdvanceAmount,
                RemainingBalance = invoice.RemainingBalance,
                Items = invoice.Items.Select(item => new InvoiceItemData
                {
                    InvoiceNumber = item.InvoiceNumber,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                }).ToList()
            }).ToList();

            return Ok(invoiceDtos);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoice(string id)
        {
            var invoice = await _context.Invoice.FindAsync(id);
            if (invoice == null)
            {
                return NotFound();
            }

            _context.Invoice.Remove(invoice);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool InvoiceExists(string id)
        {
            return _context.Invoice.Any(e => e.InvoiceNumber == id);
        }
    }
}
