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
    public class WarehouseController : ControllerBase
    {
        private readonly AppDbContext _context;
        public WarehouseController(AppDbContext context) => _context = context;

        // ================== WAREHOUSE ==================
        [HttpGet("GetWarehouses")]
        public async Task<ActionResult<IEnumerable<WarehouseDto>>> GetWarehouses()
        {
            var warehouses = await _context.Warehouses
                .Include(w => w.Racks)
                .Include(w => w.Location)
                .Select(w => new WarehouseDto
                {
                    WarehouseId = w.WarehouseId,
                    Name = w.Name,
                    LocationId = w.LocationId,
                    Racks = w.Racks.Select(r => new RackDto
                    {
                        RackId = r.RackId,
                        Name = r.Name,
                        WarehouseId = r.WarehouseId,
                        ShelfName = r.ShelfName
                    }).ToList()
                })
                .ToListAsync();

            return Ok(warehouses);
        }

        [HttpPost("AddWarehouse")]
        public async Task<ActionResult<WarehouseDto>> AddWarehouse([FromBody] CreateWarehouseDto dto)
        {
            var warehouse = new Warehouse
            {
                Name = dto.Name,
                LocationId = dto.LocationId
            };

            _context.Warehouses.Add(warehouse);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWarehouses), new { id = warehouse.WarehouseId },
                new WarehouseDto
                {
                    WarehouseId = warehouse.WarehouseId,
                    Name = warehouse.Name,
                    LocationId = warehouse.LocationId,
                    Racks = new List<RackDto>()
                });
        }

        [HttpPut("UpdateWarehouse/{id}")]
        public async Task<IActionResult> UpdateWarehouse(int id, [FromBody] UpdateWarehouseDto dto)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);
            if (warehouse == null) return NotFound();

            warehouse.Name = dto.Name;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("RemoveWarehouse/{id}")]
        public async Task<IActionResult> RemoveWarehouse(int id)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);
            if (warehouse == null) return NotFound();

            _context.Warehouses.Remove(warehouse);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ================== RACK ==================
        [HttpPost("AddRack")]
        public async Task<ActionResult<RackDto>> AddRack([FromBody] CreateRackDto dto)
        {
            var rack = new Rack
            {
                Name = dto.Name,
                WarehouseId = dto.WarehouseId,
                ShelfName = dto.ShelfName // optional, if you still want sublevel info
            };

            _context.Racks.Add(rack);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWarehouses), new { id = rack.WarehouseId },
                new RackDto { RackId = rack.RackId, Name = rack.Name, WarehouseId = rack.WarehouseId, ShelfName = rack.ShelfName });
        }

        [HttpPut("UpdateRack/{id}")]
        public async Task<IActionResult> UpdateRack(int id, [FromBody] UpdateRackDto dto)
        {
            var rack = await _context.Racks.FindAsync(id);
            if (rack == null) return NotFound();

            rack.Name = dto.Name;
            rack.ShelfName = dto.ShelfName; // optional
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("RemoveRack/{id}")]
        public async Task<IActionResult> RemoveRack(int id)
        {
            var rack = await _context.Racks.FindAsync(id);
            if (rack == null) return NotFound();

            _context.Racks.Remove(rack);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    // ================== DTOs ==================
    public class WarehouseDto
    {
        public int WarehouseId { get; set; }
        public string Name { get; set; }
        public int LocationId { get; set; }
        public List<RackDto> Racks { get; set; } = new();
    }

    public class CreateWarehouseDto
    {
        public string Name { get; set; }
        public int LocationId { get; set; }
    }

    public class UpdateWarehouseDto
    {
        public string Name { get; set; }
    }

    public class RackDto
    {
        public int RackId { get; set; }
        public string Name { get; set; }
        public int WarehouseId { get; set; }
        public string? ShelfName { get; set; } // optional, replaced Shelf entity
    }

    public class CreateRackDto
    {
        public string Name { get; set; }
        public int WarehouseId { get; set; }
        public string? ShelfName { get; set; } // optional
    }

    public class UpdateRackDto
    {
        public string Name { get; set; }
        public string? ShelfName { get; set; } // optional
    }
}
