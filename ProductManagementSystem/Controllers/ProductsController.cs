using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagementSystem.Data;
using ProductManagementSystem.DTOs;
using ProductManagementSystem.Models;

namespace ProductManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductManagementDbContext _context;

        public ProductsController(ProductManagementDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            // Fetch products and their LATEST rate
            var products = await _context.Products.Select(p => new {
                p.Id,
                p.Name,
                p.Description,
                LatestRate = _context.ProductRates
                                .Where(r => r.ProductId == p.Id)
                                .OrderByDescending(r => r.EffectiveDate)
                                .Select(r => r.Rate)
                                .FirstOrDefault()
            }).ToListAsync();

            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductDto dto)
        {
            var product = new Product { Name = dto.Name, IsActive = true };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Set Initial Rate
            if (dto.CurrentRate > 0)
            {
                _context.ProductRates.Add(new ProductRate
                {
                    ProductId = product.Id,
                    Rate = dto.CurrentRate
                });
                await _context.SaveChangesAsync();
            }

            return Ok(product);
        }

        // Update Rates - Records history
        [HttpPost("update-rate")]
        public async Task<IActionResult> UpdateRate(ProductRateUpdateDto dto)
        {
            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null) return NotFound("Product not found");

            var newRate = new ProductRate
            {
                ProductId = dto.ProductId,
                Rate = dto.NewRate,
                EffectiveDate = DateTime.Now
            };

            _context.ProductRates.Add(newRate);
            await _context.SaveChangesAsync();
            return Ok("Rate updated successfully");
        }
    }
}