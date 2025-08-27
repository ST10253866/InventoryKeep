using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryKeepApi.Data;
using InventoryKeepApi.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryKeepApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProductsController(AppDbContext context) => _context = context;

        // GET: api/Products/GetProducts
        [HttpGet("GetProducts")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            Console.WriteLine("Get all the products ");
            var products = await _context.Products
                .Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    CompanyId = p.CompanyId,
                    ProductNumber = p.ProductNumber,
                    Name = p.Name,
                    Make = p.Make,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl
                })
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/Products/GetProduct/5
        [HttpGet("GetProduct/{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var product = await _context.Products
                .Where(p => p.ProductId == id)
                .Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    CompanyId = p.CompanyId,
                    ProductNumber = p.ProductNumber,
                    Name = p.Name,
                    Make = p.Make,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl
                })
                .FirstOrDefaultAsync();

            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST: api/Products/CreateProduct
        [HttpPost("CreateProduct")]
        public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] CreateProductDto dto)
        {
            var product = new Product
            {
                CompanyId = dto.CompanyId,
                ProductNumber = dto.ProductNumber,
                Name = dto.Name,
                Make = dto.Make,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var result = new ProductDto
            {
                ProductId = product.ProductId,
                CompanyId = product.CompanyId,
                ProductNumber = product.ProductNumber,
                Name = product.Name,
                Make = product.Make,
                Description = product.Description,
                ImageUrl = product.ImageUrl
            };

            return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, result);
        }

        [HttpPost("AddProductWithInventory")]
        public async Task<ActionResult> AddProductWithInventory([FromBody] CreateProductWithInventoryDto dto)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                // Use an explicit transaction inside the execution strategy
                await using var transaction = await _context.Database.BeginTransactionAsync();

                var product = new Product
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Make = dto.Make,
                    ProductNumber = dto.ProductNumber,
                    CompanyId = dto.CompanyId,
                    ImageUrl = dto.ImageUrl
                };
                _context.Products.Add(product);
                await _context.SaveChangesAsync(); // ProductId generated

                var inventory = new Inventory
                {
                    ProductId = product.ProductId,
                    RackId = dto.RackId,
                    Quantity = dto.Quantity
                };
                _context.Inventory.Add(inventory);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new
                {
                    ProductId = product.ProductId,
                    InventoryId = inventory.InventoryId
                });
            });
        }


        // PUT: api/Products/UpdateProduct/5
        [HttpPut("UpdateProduct/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            product.ProductNumber = dto.ProductNumber;
            product.Name = dto.Name;
            product.Make = dto.Make;
            product.Description = dto.Description;
            product.ImageUrl = dto.ImageUrl;

            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Products/DeleteProduct/5
        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    // DTOs
    public class ProductDto
    {
        public int ProductId { get; set; }
        public int CompanyId { get; set; }
        public string ProductNumber { get; set; }
        public string Name { get; set; }
        public string Make { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class CreateProductDto
    {
        public int CompanyId { get; set; }
        public string ProductNumber { get; set; }
        public string Name { get; set; }
        public string Make { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class UpdateProductDto
    {
        public string ProductNumber { get; set; }
        public string Name { get; set; }
        public string Make { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class CreateProductWithInventoryDto
    {
        public string Name { get; set; }
        public string ProductNumber { get; set; }
        public string Make { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int CompanyId { get; set; }

        // Inventory info (now RackId instead of ShelfId)
        public int RackId { get; set; }
        public int Quantity { get; set; } = 0;
    }
}
