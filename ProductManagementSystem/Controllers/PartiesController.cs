using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagementSystem.Data;
using ProductManagementSystem.DTOs;
using ProductManagementSystem.Models;

namespace ProductManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PartiesController : ControllerBase
    {
        private readonly ProductManagementDbContext _context;

        public PartiesController(ProductManagementDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetParties([FromQuery] string? search, [FromQuery] string sortOrder = "asc")
        {
            var query = _context.Parties.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Name.Contains(search));

            query = sortOrder == "desc" ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name);

            return Ok(await query.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateParty(PartyDto dto)
        {
            var party = new Party { Name = dto.Name, Email = dto.Email, Phone = dto.Phone };
            _context.Parties.Add(party);
            await _context.SaveChangesAsync();
            return Ok(party);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateParty(int id, PartyDto dto)
        {
            var party = await _context.Parties.FindAsync(id);
            if (party == null) return NotFound();

            party.Name = dto.Name;
            party.Email = dto.Email;
            party.Phone = dto.Phone;
            await _context.SaveChangesAsync();
            return Ok(party);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteParty(int id)
        {
            var party = await _context.Parties.FindAsync(id);
            if (party == null) return NotFound();
            _context.Parties.Remove(party);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // Assign Product to Party
        [HttpPost("assign-product")]
        public async Task<IActionResult> AssignProduct(AssignProductDto dto)
        {
            var exists = await _context.PartyProducts.AnyAsync(pp => pp.PartyId == dto.PartyId && pp.ProductId == dto.ProductId);
            if (exists) return BadRequest("Product already assigned.");

            var assignment = new PartyProduct { PartyId = dto.PartyId, ProductId = dto.ProductId };
            _context.PartyProducts.Add(assignment);
            await _context.SaveChangesAsync();
            return Ok("Assigned successfully");
        }
    }
}