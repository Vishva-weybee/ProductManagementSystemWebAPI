using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProductManagementSystem.Data;
using ProductManagementSystem.DTOs;
using ProductManagementSystem.Models;
using System.Data; // Required for SqlDbType

namespace ProductManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly ProductManagementDbContext _context;

        public InvoicesController(ProductManagementDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice(CreateInvoiceDto dto)
        {
            var party = await _context.Parties.FindAsync(dto.PartyId);
            if (party == null) return NotFound("Party not found");

            decimal invoiceTotal = 0;
            var newInvoice = new Invoice
            {
                PartyId = dto.PartyId,
                InvoiceDate = DateTime.Now
            };

            _context.Invoices.Add(newInvoice);
            await _context.SaveChangesAsync();

            foreach (var item in dto.Items)
            {
                var latestRate = await _context.ProductRates
                    .Where(r => r.ProductId == item.ProductId)
                    .OrderByDescending(r => r.EffectiveDate)
                    .Select(r => r.Rate)
                    .FirstOrDefaultAsync();

                if (latestRate == 0) continue; // Skip items with no rate

                var line = new InvoiceLine
                {
                    InvoiceId = newInvoice.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    RateApplied = latestRate
                };

                invoiceTotal += (item.Quantity * latestRate);
                _context.InvoiceLines.Add(line);
            }

            newInvoice.TotalAmount = invoiceTotal;
            await _context.SaveChangesAsync();

            return Ok(new { InvoiceId = newInvoice.Id, TotalAmount = invoiceTotal });
        }

        // --- UPDATED SEARCH METHOD ---
        [HttpGet("search")]
        public async Task<IActionResult> SearchInvoices(
            [FromQuery] int partyId,
            [FromQuery] string? product,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] string sortCol = "InvoiceDate",
            [FromQuery] string sortDir = "DESC")
        {
            // 1. Explicitly define SQL Parameters to avoid Type Mismatches
            var pPartyId = new SqlParameter("@PartyId", SqlDbType.Int) { Value = partyId };

            // Handle Product Name: If null or empty, send DBNull
            var pProduct = new SqlParameter("@ProductName", SqlDbType.NVarChar, 100)
            {
                Value = string.IsNullOrWhiteSpace(product) ? DBNull.Value : product
            };

            // Handle Dates: If null, send DBNull
            var pFrom = new SqlParameter("@FromDate", SqlDbType.DateTime)
            {
                Value = fromDate.HasValue ? fromDate.Value : DBNull.Value
            };

            var pTo = new SqlParameter("@ToDate", SqlDbType.DateTime)
            {
                Value = toDate.HasValue ? toDate.Value : DBNull.Value
            };

            var pSortCol = new SqlParameter("@SortColumn", SqlDbType.NVarChar, 50) { Value = sortCol };
            var pSortDir = new SqlParameter("@SortDirection", SqlDbType.NVarChar, 4) { Value = sortDir };

            // 2. Execute Stored Procedure
            // We use {0}, {1}... placeholders to map parameters safely
            var query = "EXEC sp_GetInvoicesByParty @PartyId, @ProductName, @FromDate, @ToDate, @SortColumn, @SortDirection";

            var result = await _context.InvoiceSearchResults
                .FromSqlRaw(query, pPartyId, pProduct, pFrom, pTo, pSortCol, pSortDir)
                .ToListAsync();

            return Ok(result);
        }
    }
}