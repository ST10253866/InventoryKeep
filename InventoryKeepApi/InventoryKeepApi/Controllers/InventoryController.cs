using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryKeepApi.Data;
using OfficeOpenXml;
using InventoryKeepApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace InventoryKeepApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly AppDbContext _context;
        public InventoryController(AppDbContext context) => _context = context;

        [HttpGet("GetInventory")]
        public async Task<ActionResult<IEnumerable<InventoryDto>>> GetInventory()
        {
            Console.WriteLine("Get all the Innvtory ");
            var inventory = await (from i in _context.Inventory
                                   join p in _context.Products on i.ProductId equals p.ProductId
                                   join r in _context.Racks on i.RackId equals r.RackId
                                   join w in _context.Warehouses on r.WarehouseId equals w.WarehouseId
                                   select new InventoryDto
                                   {
                                       InventoryId = i.InventoryId,
                                       Quantity = i.Quantity,
                                       ProductId = p.ProductId,
                                       ProductName = p.Name,
                                       RackId = r.RackId,
                                       RackName = r.Name,
                                       ShelfName = r.ShelfName,
                                       WarehouseId = w.WarehouseId,
                                       WarehouseName = w.Name
                                   })
                       .AsNoTracking()
                       .ToListAsync();

            return Ok(inventory);
        }

        [HttpGet("GetInventoryItem/{id}")]
        public async Task<ActionResult<InventoryDto>> GetInventoryItem(int id)
        {
            var item = await _context.Inventory
                .Include(i => i.Product)
                .AsNoTracking()
                .Include(i => i.Rack)
                    .ThenInclude(r => r.Warehouse)
                .Where(i => i.InventoryId == id)
                .Select(i => new InventoryDto
                {
                    InventoryId = i.InventoryId,
                    Quantity = i.Quantity,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    RackId = i.RackId,
                    RackName = i.Rack.Name,
                    ShelfName = i.Rack.ShelfName,          // optional
                    WarehouseId = i.Rack.Warehouse.WarehouseId,
                    WarehouseName = i.Rack.Warehouse.Name
                })
                .FirstOrDefaultAsync();

            if (item == null) return NotFound();
            return item;
        }

        [HttpPost("CreateInventory")]
        public async Task<ActionResult<InventoryDto>> CreateInventory([FromBody] CreateInventoryDto dto)
        {
            var inventory = new Inventory
            {
                Quantity = dto.Quantity,
                ProductId = dto.ProductId,
                RackId = dto.RackId   // now points to Rack
            };

            _context.Inventory.Add(inventory);
            await _context.SaveChangesAsync();

            return await GetInventoryItem(inventory.InventoryId);
        }

        [HttpPut("UpdateInventory/{id}")]
        public async Task<IActionResult> UpdateInventory(int id, [FromBody] UpdateInventoryDto dto)
        {
            var inventory = await _context.Inventory.FindAsync(id);
            if (inventory == null) return NotFound();

            inventory.Quantity = dto.Quantity;
            inventory.ProductId = dto.ProductId;
            inventory.RackId = dto.RackId;

            _context.Entry(inventory).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("DeleteInventory/{id}")]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            var item = await _context.Inventory.FindAsync(id);
            if (item == null) return NotFound();

            _context.Inventory.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        
        [HttpGet("ExportToExcel")]
        public async Task<IActionResult> ExportToExcel()
        {
            // Only select the fields you need
            var inventory = await _context.Inventory
                .AsNoTracking()
                .Select(i => new
                {
                    i.InventoryId,
                    i.Quantity,
                    ProductName = i.Product.Name,
                    RackName = i.Rack.Name,
                    ShelfName = i.Rack.ShelfName,
                    WarehouseName = i.Rack.Warehouse.Name
                })
                .ToListAsync();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add("Inventory");

            // Load the collection directly into the worksheet starting at A1
            sheet.Cells["A1"].LoadFromCollection(inventory, true);

            var fileBytes = package.GetAsByteArray();

            return File(fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Inventory.xlsx");
        }

    }

    // ================== DTOs ==================
    public class InventoryDto
    {
        public int InventoryId { get; set; }
        public int Quantity { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int RackId { get; set; }
        public string RackName { get; set; }
        public string? ShelfName { get; set; }       // optional, stored in Rack
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
    }

    public class CreateInventoryDto
    {
        public int Quantity { get; set; } = 0;
        public int ProductId { get; set; }
        public int RackId { get; set; }  // changed from ShelfId
    }

    public class UpdateInventoryDto
    {
        public int Quantity { get; set; } = 0;
        public int ProductId { get; set; }
        public int RackId { get; set; }  // changed from ShelfId
    }
}
